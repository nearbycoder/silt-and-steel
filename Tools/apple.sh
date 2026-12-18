#!/usr/bin/env bash
# Build the iOS device or Simulator project exported by Tools/build.mjs.
# This creates a local test build and never selects a signing identity.
set -euo pipefail
project="${2:-Builds}"
output="${3:-Builds/Native}"
case "${1:-}" in
    device) target=iOS ; sdk=iphoneos ; destination="generic/platform=iOS" ;;
    sim) target=iOS-Simulator ; sdk=iphonesimulator ; destination="generic/platform=iOS Simulator" ;;
    *) echo "Usage: Tools/apple.sh device|sim [project-root] [output-root]" >&2; exit 1 ;;
esac
mkdir -p "$output"
dir="$(cd "$project/$target" && pwd)"
out="$(cd "$output" && pwd)/$sdk"
log="$out.log"
xcodebuild -project "$dir/Unity-iPhone.xcodeproj" -scheme Unity-iPhone -configuration Release -sdk "$sdk" -destination "$destination" \
    -derivedDataPath "$out" -jobs "${SILT_JOBS:-8}" ARCHS=arm64 CODE_SIGNING_ALLOWED=NO CODE_SIGNING_REQUIRED=NO \
    COMPILER_INDEX_STORE_ENABLE=NO ENABLE_BITCODE=NO >"$log" 2>&1 || {
        grep -Ei 'error: |failed|Compilation Result' "$log" | tail -24 | cut -c1-270 || true
        tail -10 "$log"|cut -c1-200
        exit 1
    }
tail -6 "$log"|cut -c1-200
find "$out/Build/Products/Release-$sdk" -name '*.app' -maxdepth 1
