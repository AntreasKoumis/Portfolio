
class RSA:
    def __init__(self):
        self.p = int(input("Gebe eine Primzahl p ein: "))
        self.q = int(input("Gebe eine Primzahl q ein: "))
        self.e = int(input("Gebe eine Nummer e ein: "))

        self.n = self.p * self.q
        self.phi = (self.p - 1) * (self.q - 1)

        self.d = self.berechne_d(self.e, self.phi)

        self.e2 = int(input("Gebe die Nummer e von Partner B ein: "))
        self.n2 = int(input("Gebe das n von Partner B ein: "))

    def berechne_d(self, e, phi):
        t, neuer_t = 0, 1
        r, neuer_r = phi, e

        while neuer_r != 0:
            quotient = r // neuer_r

            t, neuer_t = neuer_t, t - quotient * neuer_t
            r, neuer_r = neuer_r, r - quotient * neuer_r

        if r != 1:
            return None

        if t < 0:
            t += phi

        return t

    def verschluesseln(self, text):
        verschluesselt = []

        for zeichen in text:
            c = pow(ord(zeichen), self.e2, self.n2)
            verschluesselt.append(c)

        return verschluesselt

    def entschluesseln(self, verschluesselt):
        entschluesselt = []

        for c in verschluesselt:
            m = pow(c, self.d, self.n)
            entschluesselt.append(chr(m))

        return ''.join(entschluesselt)


rsa = RSA()

verschluesselt = rsa.verschluesseln("HALLO")
print("Verschlüsselt:", verschluesselt)

entschluesselt = rsa.entschluesseln(verschluesselt)
print("Entschlüsselt:", entschluesselt)