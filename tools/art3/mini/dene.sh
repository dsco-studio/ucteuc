#!/bin/bash
# dene.sh <cikis.jpg> <olcek> "komut1" "komut2" ...  : her komutu calistirip yan yana dizer
C=$1; O=$2; shift 2; D=$(dirname $0); bash $D/derle.sh 2>&1 | grep -E "error" | head -5; A=(); i=0; F=()
for k in "$@"; do mkdir -p /home/claude/vz3d/dok3/$i; dotnet /home/claude/vz3d/mini_out/mini.dll /home/claude/vz3d/dok3/$i $k | tr '\n' ' '; A+=(/home/claude/vz3d/dok3/$i /tmp/_dene$i.png); F+=(/tmp/_dene$i.png); i=$((i+1)); done; echo
nice node $D/ciz.js "${A[@]}" | grep -v "tamam 0"; python3 - "$C" "$O" "${F[@]}" <<'P'
import sys; from PIL import Image
I=[Image.open(f).convert('RGB') for f in sys.argv[3:]]; o=float(sys.argv[2]); I=[i.resize((int(i.width*o),int(i.height*o)),Image.LANCZOS) for i in I]; h=max(i.height for i in I); c=Image.new('RGB',(sum(i.width for i in I)+6*(len(I)-1),h),(255,255,255)); x=0
for i in I: c.paste(i,(x,0)); x+=i.width+6
c.save(sys.argv[1],quality=90)
P
