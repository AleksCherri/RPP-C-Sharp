set -e

# Пути до эмулятора и явы
export ANDROID_HOME=/home/alex/Android/Sdk
export JAVA_HOME=/home/alex/.cache/jdk-21
export PATH=$JAVA_HOME/bin:$PATH

ADB="$ANDROID_HOME/platform-tools/adb"

if ! "$ADB" devices | grep -q 'emulator-'; then
  nohup "$ANDROID_HOME/emulator/emulator" -avd maui37 -gpu swiftshader_indirect -no-snapshot -no-boot-anim \
    > "$HOME/.cache/maui37-emulator.log" 2>&1 &
fi

"$ADB" wait-for-device shell 'while [ "$(getprop sys.boot_completed)" != "1" ]; do sleep 2; done'

cd "/home/alex/Рабочий стол/rpp"
dotnet run --project RPP-C-Sharp/NotesChernyavski.csproj -f net11.0-android
