# LunarLanderControl

**Beskrivelse**
Programmet indeholder en simpel styringsalgoritme til en Lunar Lander.  
Algoritmen sikrer, at brændstof kun bruges i det kritiske interval tæt på overfladen.

Logik:
- Thruster er slukket når højde > 100
- Thruster er tændt når 1 ≤ højde ≤ 100
- Thruster er slukket når højde ≤ 0

**Sådan bruges programmet**
1. Åbn i JetBrains Rider.
2. Tryk F5.
3. Læs output i konsollen.

**Eksempel på resultat**
altitude=150, thruster=0 [OK]
altitude=100, thruster=1 [OK]
altitude=50, thruster=1 [OK]
altitude=0, thruster=0 [OK]
altitude=-1, thruster=0 [OK]


**Hvorfor denne løsning?**
Reglerne er valgt for at balancere mellem brændstofbesparelse og sikker landing:
- Over 100 -> ingen grund til at tænde thruster.
- 1–100 -> kritisk zone, hvor thruster skal være aktiv.
- ≤ 0 -> landeren er allerede på eller under jorden.  
