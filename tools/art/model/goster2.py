from goster import *; from vapur import vapur,koltuk,GZ,olcu
if __name__=='__main__':
    K=kedi_orgu(0.024); s=temiz(); s.cycles.samples=24; isik(s,(0,0,0.4),16,56,20,0,'3FC3DD',boy=(1000,700))
    for i,(sat,x,r,do,dolu) in enumerate([(2,-3.3,'FF5A5F',8,3),(3,-1.15,'FFC22E',0,6),(4,1.15,'3E8BFF',-6,5),(3,3.3,'46C46B',188,2)]):
        M=birles(vapur(sat)); print(sat,len(M[1])); o=nesne('v%d'%i,M,r); o.location=(x,0,0); o.rotation_euler=(0,0,math.radians(do))
        for (kx,ky) in koltuk(sat)[:dolu]:
            k=nesne('kk',K,r); k.parent=o; k.location=(kx,ky,GZ+0.02); k.scale=(0.56,)*3; k.rotation_euler=(0,0,-math.radians(do)+math.radians(np.random.uniform(-12,12)))
    ciz(s,'/tmp/vapur1.png')
