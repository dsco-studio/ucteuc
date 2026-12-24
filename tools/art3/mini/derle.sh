#!/bin/bash
# mini.dll: Gor/*.cs + kucuk Unity taklidi (Mini.cs) + surucu
cd "$(dirname "$0")"; S=../../../Vizir/Assets/Vizir/Scripts
CSC=$(ls /usr/lib/dotnet/sdk/*/Roslyn/bincore/csc.dll | head -1); RT=$(ls -d /usr/lib/dotnet/shared/Microsoft.NETCore.App/8.* | head -1)
REFS=""; for f in $RT/*.dll; do case $(basename $f) in Microsoft.VisualBasic*|*Native*) ;; *) REFS="$REFS -r:$f";; esac; done; O=${1:-/home/claude/vz3d/mini_out}; mkdir -p $O
dotnet $CSC -nologo -noconfig -nostdlib -optimize+ -langversion:9.0 -target:exe -nowarn:0162,0169,0414,0649,0108,0660,0661 $REFS -out:$O/mini.dll Mini.cs Surucu.cs $S/Gor/*.cs $S/Core/VZRules.cs $S/Core/VZLevels.cs $S/Systems/VZAnim.cs 2>&1 | grep -v warning | head -40
printf '{"runtimeOptions":{"tfm":"net8.0","framework":{"name":"Microsoft.NETCore.App","version":"%s"}}}' "$(basename $RT)" > $O/mini.runtimeconfig.json; ls -la $O/mini.dll | awk '{print $5}'
