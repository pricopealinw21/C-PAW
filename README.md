# Proiect PAW - Sistem Livrări la Domiciliu

## Descriere
Aplicație Windows Forms pentru managementul livrărilor la domiciliu, dezvoltată în C# pentru cursul Programarea Aplicațiilor Windows (PAW).

## Funcționalități
- **Management Clienți**: Adăugare, vizualizare și gestionare informații clienți
- **Management Comenzi**: Creare comenzi cu produse multiple, statusuri și date livrare
- **Management Facturi**: Generare facturi cu calcul TVA și status plată

## Tehnologii Folosite
- **.NET 6.0**
- **Windows Forms**
- **C#**

## Structura Proiectului
```
LivrariDomiciliu/
├── Models/                 # Clasele de date
│   ├── Clienti.cs         # Clasa pentru gestionarea clienților
│   ├── Comenzi.cs         # Clasa pentru gestionarea comenzilor
│   └── Facturi.cs         # Clasa pentru gestionarea facturilor
├── Forms/                 # Formularele aplicației
│   ├── ClientForm.cs      # Formular adăugare/editare clienți
│   ├── ComandaForm.cs     # Formular adăugare/editare comenzi
│   ├── FacturaForm.cs     # Formular adăugare/editare facturi
│   └── ProdusForm.cs      # Formular adăugare produse în comandă
├── Documentatie/          # Documentația proiectului
│   └── Design_Interfata.md # Explicații detaliate ale design-ului
├── Form1.cs               # Formularul principal
├── Program.cs             # Punctul de intrare
└── README.md              # Acest fișier
```

## Cum se utilizează
1. Deschideți soluția în Visual Studio 2022
2. Rulați proiectul (F5 sau butonul Start)
3. Utilizați interfața cu tab-uri pentru a gestiona clienți, comenzi și facturi

## Capturi de ecran
*(Se pot adăuga capturi de ecran pentru a ilustra funcționalitățile)*

## Autor
Proiect dezvoltat pentru cursul PAW - Universitatea [Nume Universitate]

## Cerințe de sistem
- Windows 10/11
- .NET 6.0 Runtime
- Visual Studio 2022 (pentru development)

## Licență
Acest proiect este creat exclusiv pentru scopuri educaționale.
