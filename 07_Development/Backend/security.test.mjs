import { readFileSync } from 'node:fs';
import { before, after, test } from 'node:test';
import { initializeTestEnvironment, assertFails, assertSucceeds } from '@firebase/rules-unit-testing';
import { doc, setDoc, getDoc, getDocs, collection, query, where, serverTimestamp, writeBatch, deleteDoc, Timestamp } from 'firebase/firestore';
let env;
before(async () => { env = await initializeTestEnvironment({projectId:'demo-bloom-bounce',firestore:{host:'127.0.0.1',port:18085,rules:readFileSync('firestore.rules','utf8')}}); });
after(async () => { await env.cleanup(); });
const db = uid => env.authenticatedContext(uid,{email_verified:true,firebase:{sign_in_provider:'password'}}).firestore();
test('private saves are accessible only by their owner', async () => {
  const alice = db('alice'), bob = db('bob');
  await assertSucceeds(setDoc(doc(alice,'players/alice/private/save'),{schema:1,payload:'{}',updatedAt:serverTimestamp()}));
  await assertSucceeds(getDoc(doc(alice,'players/alice/private/save')));
  await assertFails(getDoc(doc(bob,'players/alice/private/save')));
  await assertFails(setDoc(doc(bob,'players/alice/private/save'),{schema:1,payload:'{}',updatedAt:serverTimestamp()}));
  await assertFails(getDoc(doc(env.unauthenticatedContext().firestore(),'players/alice/private/save')));
});
test('unverified users cannot upload; profile lookup cannot expose an email or enumerate users', async () => {
  const a = db('alice');
  await assertSucceeds(setDoc(doc(a,'players/alice'),{createdAt:serverTimestamp()}));
  await assertFails(setDoc(doc(a,'players/alice'),{createdAt:serverTimestamp(),email:'private@example.test'}));
  await assertSucceeds(getDoc(doc(db('bob'),'players/alice')));
  await assertFails(getDocs(collection(db('bob'),'players')));
  const unverified=env.authenticatedContext('unverified',{email_verified:false,firebase:{sign_in_provider:'password'}}).firestore();
  await assertFails(setDoc(doc(unverified,'players/unverified/private/save'),{schema:1,payload:'{}',updatedAt:serverTimestamp()}));
});
test('save schema, bounds and server timestamps are enforced', async () => {
  const ref=doc(db('alice'),'players/alice/private/save');
  await assertFails(setDoc(ref,{schema:1,payload:'a'.repeat(250001),updatedAt:serverTimestamp()}));
  await assertFails(setDoc(ref,{schema:2,payload:'{}',updatedAt:serverTimestamp()}));
  await assertFails(setDoc(ref,{schema:1,payload:'{}',updatedAt:Timestamp.fromMillis(0)}));
});
test('Facebook accounts without an email can save, but an unverified password account cannot claim that privilege', async () => {
  const fb=env.authenticatedContext('facebook-player',{firebase:{sign_in_provider:'facebook.com'}}).firestore();
  await assertSucceeds(setDoc(doc(fb,'players/facebook-player/private/save'),{schema:1,payload:'{}',updatedAt:serverTimestamp()}));
  const password=env.authenticatedContext('password-player',{firebase:{sign_in_provider:'password'}}).firestore();
  await assertFails(setDoc(doc(password,'players/password-player/private/save'),{schema:1,payload:'{}',updatedAt:serverTimestamp()}));
});
test('verified Google owners can sync; unverified and anonymous sessions cannot upload', async () => {
  const google=env.authenticatedContext('google-player',{email_verified:true,firebase:{sign_in_provider:'google.com'}}).firestore();
  const value={schema:1,payload:'{}',updatedAt:serverTimestamp()};
  await assertSucceeds(setDoc(doc(google,'players/google-player'),{createdAt:serverTimestamp()}));
  await assertSucceeds(setDoc(doc(google,'players/google-player/private/save'),value));
  await assertFails(getDoc(doc(google,'players/alice/private/save')));
  for(const provider of ['google.com','anonymous']) {
    const uid='unverified-'+provider.replace('.','-');
    const unverified=env.authenticatedContext(uid,{email_verified:false,firebase:{sign_in_provider:provider}}).firestore();
    await assertFails(setDoc(doc(unverified,'players/'+uid+'/private/save'),value));
  }
});
test('invitations require authentic sender, recipient, cooldown and matching clock batch', async () => {
  const a=db('alice'), b=db('bob'), c=db('charlie');
  await assertSucceeds(setDoc(doc(b,'players/bob'),{createdAt:serverTimestamp()}));
  const value={sender:'alice',recipient:'bob',code:'BB1-04-4-ABCDEF',level:4,sentAt:serverTimestamp()};
  await assertFails(setDoc(doc(a,'invitations/alice'),value));
  const send=()=>{const batch=writeBatch(a);batch.set(doc(a,'players/alice/private/challengeClock'),{sentAt:serverTimestamp()});batch.set(doc(a,'invitations/alice'),value);return batch.commit();};
  await assertSucceeds(send());
  await assertFails(send());
  await assertSucceeds(getDocs(query(collection(b,'invitations'),where('recipient','==','bob'))));
  await assertFails(getDoc(doc(c,'invitations/alice')));
  await assertFails(setDoc(doc(c,'invitations/alice'),value));
  await assertFails(deleteDoc(doc(c,'invitations/alice')));
  await assertSucceeds(deleteDoc(doc(b,'invitations/alice')));
  await assertFails(send());
});
