#!/bin/sh
set -eu
PROJECT=$(CDPATH= cd -- "$(dirname -- "$0")" && pwd)
UNITY_EDITOR=${UNITY_EDITOR:-/Applications/Unity/Hub/Editor/6000.3.25f1/Unity.app/Contents/MacOS/Unity}
mkdir -p "$PROJECT/Logs"
"$UNITY_EDITOR" -batchmode -nographics -quit -projectPath "$PROJECT" -buildTarget iOS -executeMethod BloomBounce.Editor.MobileBuild.IOS -logFile "$PROJECT/Logs/iOS.log"
printf '%s\n' 'Open Builds/iOS/Unity-iPhone.xcodeproj in Xcode, select your team and connected iPhone, then build and run.'
