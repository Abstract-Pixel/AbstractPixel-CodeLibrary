import json,sys,os
base,new=sys.argv[1],sys.argv[2]
keys=["activeScene","activeStates","topState","topStateApplied","timeScale","cursorLock","cursorVisible","visibleMenus","inputMaps","hud","mainMenuPanel","audioDuckingState","isLoading","screen"]
def seq(path):
    d=json.load(open(path,encoding='utf-8-sig'))
    out=[]
    for s in d["snapshots"]:
        row=tuple((k,json.dumps(s.get(k))) for k in keys)
        if not out or out[-1][1]!=row: out.append((s["step"],row))
    return out
for n in sorted(os.listdir(base)):
    if not n.endswith(".json"): continue
    b=seq(os.path.join(base,n)); p=os.path.join(new,n)
    if not os.path.exists(p): print(n,"NO NEW FILE"); continue
    w=seq(p)
    # distinct value sets per key
    print("==",n,"base rows",len(b),"new rows",len(w))
    for k in keys:
        bv=sorted({dict(r)[k] for _,r in b}); wv=sorted({dict(r)[k] for _,r in w})
        if bv!=wv: print("  ",k,"BASE-ONLY",[x for x in bv if x not in wv],"NEW-ONLY",[x for x in wv if x not in bv])
