a=0
b=0
c=0
joe = False

def inputs():
    try:
        print("A oldal")
        a = int(input())
        print("B oldal")
        b = int(input())
        print("C oldal")
        c = int(input())
        joe = True
    except:
        print("hibás bevitel")


while not joe:
    inputs()

if (a+b>c) and (a+c > b) and (b+c > a):
    print("megszerkezthető")
else:
    print("nem szerkeszthető meg")
