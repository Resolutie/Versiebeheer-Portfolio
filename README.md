# Commit messages – Kassa

## Voorbereiding

1. Kopieer de map `Kassa` naar je eigen repository.
2. Open het C#-project en start de applicatie.
3. Commit en push de originele code naar `main`.
4. Maak de branch `feature/refactoring` aan.

## Refactoring

Voer de opdrachten in volgorde uit. Test na iedere opdracht de applicatie en maak een aparte commit voordat je verdergaat. De werking mag niet veranderen.

1. Geef alle variabelen duidelijke namen.
2. Maak een methode voor het berekenen van het subtotaal.
3. Maak een methode voor het berekenen van de korting.
4. Maak een methode voor het berekenen van de btw.
5. Maak een methode voor het berekenen van het te betalen bedrag.
6. Verplaats het tonen van de kassabon naar een aparte methode.
7. Vervang de vaste kortingsgrenzen, kortingspercentages en het btw-percentage door constanten.

Bedenk zelf de namen, parameters en returntypes van de methodes.

Push je branch en merge deze naar `main`. Behoud de afzonderlijke commits.

## Bugfix

8. Maak vanuit de bijgewerkte `main` de branch `fix/input-validation` aan. Zorg dat de applicatie niet crasht bij ongeldige invoer en geen negatieve prijzen of aantallen accepteert. Test, commit, push en merge naar `main`.

## Commit messages

Schrijf na iedere opdracht een concrete Engelse commit message. Gebruik `refactor: ...` voor opdracht 1 t/m 7 en `fix: ...` voor opdracht 8. Bedenk zelf de beschrijvingen.

## Inleveren

Controleer je commits met `git log --oneline --graph --all`. Push `main` naar GitHub en stuur de repositorylink naar ytopal@novacollege.nl.
