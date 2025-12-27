CREATE TABLE Apotekarska_ustanova (
    ID INT PRIMARY KEY IDENTITY(1,1)
);

CREATE TABLE Prodajna_jedinica (
    ID INT PRIMARY KEY IDENTITY(1,1),
    Broj VARCHAR(255) NOT NULL,
    Ulica VARCHAR(255) NOT NULL,
    Postanski_broj CHAR(5) NOT NULL,
    Naziv VARCHAR(255) NOT NULL,
    Tip VARCHAR(255) NOT NULL,
    Mesto VARCHAR(255) NOT NULL,
    ID_Apotekarska_ustanova INT NOT NULL FOREIGN KEY REFERENCES Apotekarska_ustanova(ID),
    Maticni_broj_Farmaceut CHAR(13) NOT NULL FOREIGN KEY REFERENCES Farmaceut(Maticni_broj),
    Komercijalni_naziv_Lek VARCHAR(255) FOREIGN KEY REFERENCES Lek(Komercijalni_naziv),
    Izvestaj_lekara VARCHAR(MAX)
);

CREATE TABLE Zaposleni (
    Maticni_broj CHAR(13) PRIMARY KEY,
    Ime VARCHAR(255) NOT NULL,
    Prezime VARCHAR(255) NOT NULL,
    Datum_Rodjenja DATE NOT NULL,
    Telefon VARCHAR(20),
    Adresa VARCHAR(255),
    Datum_Zaposlenja DATE NOT NULL,
    Tip_Posla VARCHAR(255) NOT NULL
);

CREATE TABLE Firma (
    Firma_id INT PRIMARY KEY IDENTITY(1,1),
    Zemlja VARCHAR(255) NOT NULL
);

CREATE TABLE Lek (
    Komercijalni_naziv VARCHAR(255) PRIMARY KEY,
    Hemijski_naziv VARCHAR(255) NOT NULL,
    Dejstvo VARCHAR(MAX),
    Firma_id INT NOT NULL FOREIGN KEY REFERENCES Firma(Firma_id)
);

CREATE TABLE Primarna_Grupa (
    ID INT PRIMARY KEY IDENTITY(1,1),
    Naziv_Grupe VARCHAR(255) NOT NULL,
    Komercijalni_naziv_Lek VARCHAR(255) NOT NULL FOREIGN KEY REFERENCES Lek(Komercijalni_naziv)
);

CREATE TABLE Sekundarna_Kategorija (
    ID INT PRIMARY KEY IDENTITY(1,1),
    Naziv_Kategorije VARCHAR(255) NOT NULL
);

CREATE TABLE Oblik_Pakovanja (
    ID INT PRIMARY KEY IDENTITY(1,1),
    Rok_Trajanja DATE,
    Nacin_Cuvanja VARCHAR(255),
    Ambalaza VARCHAR(255),
    Velicina_Pakovanja VARCHAR(255),
    Kolicina_Aktivne_Supstance DECIMAL(10,2),
    Jedinica_Mere VARCHAR(255),
    Komercijalni_naziv_Lek VARCHAR(255) NOT NULL FOREIGN KEY REFERENCES Lek(Komercijalni_naziv)
);

CREATE TABLE Distributer (
    Distributer_id INT PRIMARY KEY IDENTITY(1,1)
);

CREATE TABLE Zaliha (
    ID INT PRIMARY KEY IDENTITY(1,1),
    Datum_Poslednje_Isporuke DATE,
    Kolicina_Na_Stanju INT NOT NULL,
    ID_Prodajna_jedinica INT NOT NULL FOREIGN KEY REFERENCES Prodajna_jedinica(ID),
    Komercijalni_naziv_Lek VARCHAR(255) NOT NULL FOREIGN KEY REFERENCES Lek(Komercijalni_naziv),
    Maticni_broj_Magacioner CHAR(13) NOT NULL FOREIGN KEY REFERENCES Zaposleni(Maticni_broj)
);

CREATE TABLE Recept (
    Serijski_broj VARCHAR(255) PRIMARY KEY,
    Sifra_lekara VARCHAR(255) NOT NULL,
    Datum DATE NOT NULL,
    Status VARCHAR(255) NOT NULL,
    Naziv_Ustanove VARCHAR(255),
    ID_Prodajna_jedinica INT NOT NULL FOREIGN KEY REFERENCES Prodajna_jedinica(ID)
);

CREATE TABLE Apoteka_sa_laboratorijom (
    ID_Prodajna_jedinica INT PRIMARY KEY,
    FOREIGN KEY (ID_Prodajna_jedinica) REFERENCES Prodajna_jedinica(ID)
);

CREATE TABLE Specijalizovana (
    ID_Prodajna_jedinica INT PRIMARY KEY,
    FOREIGN KEY (ID_Prodajna_jedinica) REFERENCES Prodajna_jedinica(ID)
);

CREATE TABLE Standardna_apoteka (
    ID_Prodajna_jedinica INT PRIMARY KEY,
    FOREIGN KEY (ID_Prodajna_jedinica) REFERENCES Prodajna_jedinica(ID)
);

CREATE TABLE Farmaceut (
    Maticni_broj CHAR(13) PRIMARY KEY,
    Datum_Diplomiranja DATE,
    Broj_Licence VARCHAR(255),
    Datum_Obnove_Licence DATE,
    Specijalnost VARCHAR(255),
    FOREIGN KEY (Maticni_broj) REFERENCES Zaposleni(Maticni_broj)
);

CREATE TABLE Magacioner (
    Maticni_broj CHAR(13) PRIMARY KEY,
    FOREIGN KEY (Maticni_broj) REFERENCES Zaposleni(Maticni_broj)
);

CREATE TABLE Tehnicar (
    Maticni_broj CHAR(13) PRIMARY KEY,
    Nivo_Obrazovanja VARCHAR(255),
    FOREIGN KEY (Maticni_broj) REFERENCES Zaposleni(Maticni_broj)
);

CREATE TABLE Menadzer (
    Maticni_broj CHAR(13) PRIMARY KEY,
    Broj_apoteka INT,
    FOREIGN KEY (Maticni_broj) REFERENCES Zaposleni(Maticni_broj)
);

CREATE TABLE Kontrola (
    ID INT PRIMARY KEY IDENTITY(1,1),
    Maticni_broj CHAR(13) NOT NULL FOREIGN KEY REFERENCES Zaposleni(Maticni_broj),
    Prodajno_mesto INT FOREIGN KEY REFERENCES Prodajna_jedinica(ID),
    Datum DATE
);

CREATE TABLE Stavke_Recepta (
    ID INT PRIMARY KEY IDENTITY(1,1),
    Serijski_broj VARCHAR(255) NOT NULL FOREIGN KEY REFERENCES Recept(Serijski_broj),
    Kolicina INT NOT NULL,
    Preporucena_Doza VARCHAR(255),
    Komercijalni_naziv_Lek VARCHAR(255) FOREIGN KEY REFERENCES Lek(Komercijalni_naziv),
    ID_Oblik_Pakovanja INT FOREIGN KEY REFERENCES Oblik_Pakovanja(ID)
);

CREATE TABLE Pripada_Kategoriji (
    Komercijalni_naziv_Lek VARCHAR(255) NOT NULL,
    ID_Sekundarna_Kategorija INT NOT NULL,
    PRIMARY KEY (Komercijalni_naziv_Lek, ID_Sekundarna_Kategorija),
    FOREIGN KEY (Komercijalni_naziv_Lek) REFERENCES Lek(Komercijalni_naziv),
    FOREIGN KEY (ID_Sekundarna_Kategorija) REFERENCES Sekundarna_Kategorija(ID)
);

CREATE TABLE Dolaze (
    Komercijalni_naziv_Lek VARCHAR(255) NOT NULL,
    Distributer_id INT NOT NULL,
    Datum_Isporuke DATE,
    PRIMARY KEY (Komercijalni_naziv_Lek, Distributer_id),
    FOREIGN KEY (Komercijalni_naziv_Lek) REFERENCES Lek(Komercijalni_naziv),
    FOREIGN KEY (Distributer_id) REFERENCES Distributer(Distributer_id)
);

CREATE TABLE Radi (
    ID_Prodajna_jedinica INT NOT NULL,
    Maticni_broj_Zaposleni CHAR(13) NOT NULL,
    Raspored_rada VARCHAR(255),
    PRIMARY KEY (ID_Prodajna_jedinica, Maticni_broj_Zaposleni),
    FOREIGN KEY (ID_Prodajna_jedinica) REFERENCES Prodajna_jedinica(ID),
    FOREIGN KEY (Maticni_broj_Zaposleni) REFERENCES Zaposleni(Maticni_broj)
);

CREATE TABLE Radno_vreme (
    Radno_vreme_id INT PRIMARY KEY IDENTITY(1,1),
    Vreme_Od TIME,
    Vreme_Do TIME,
    Dan_U_Nedelji VARCHAR(255),
    ID_Prodajna_jedinica INT NOT NULL FOREIGN KEY REFERENCES Prodajna_jedinica(ID)
);

CREATE TABLE Indikacije (
    Indikacije_id INT PRIMARY KEY IDENTITY(1,1),
    Naziv VARCHAR(255) NOT NULL,
    Komercijalni_naziv_Lek VARCHAR(255) NOT NULL FOREIGN KEY REFERENCES Lek(Komercijalni_naziv)
);

CREATE TABLE Kontraindikacije (
    Kontraindikacije_id INT PRIMARY KEY IDENTITY(1,1),
    Naziv VARCHAR(255) NOT NULL,
    Komercijalni_naziv_Lek VARCHAR(255) NOT NULL FOREIGN KEY REFERENCES Lek(Komercijalni_naziv)
);

CREATE TABLE Nezeljeni_Efekti (
    Nezeljeni_Efekti_id INT PRIMARY KEY IDENTITY(1,1),
    Naziv VARCHAR(255) NOT NULL,
    Komercijalni_naziv_Lek VARCHAR(255) NOT NULL FOREIGN KEY REFERENCES Lek(Komercijalni_naziv)
);

CREATE TABLE Sertifikati (
    Sertifikati_id INT PRIMARY KEY IDENTITY(1,1),
    Naziv VARCHAR(255) NOT NULL,
    Datum_Izdavanja DATE,
    Datum_Isteka DATE,
    Maticni_broj_Zaposleni CHAR(13) NOT NULL FOREIGN KEY REFERENCES Zaposleni(Maticni_broj)
);

CREATE TABLE Prodaja_Recept(
    ID_Prodajna_jedinica INT NOT NULL,
    Komercijalni_naziv_Lek VARCHAR(255) NOT NULL,
    Serijski_broj_Recept VARCHAR(255) NOT NULL,
    Procenat_participacija DECIMAL(5,4),
    Kontrolisana_Kolicina VARCHAR(255),
    Datum_Realizacije DATE,
    Maticni_broj_Farmaceut_Realizator CHAR(13),
    PRIMARY KEY (ID_Prodajna_jedinica, Komercijalni_naziv_Lek, Serijski_broj_Recept),
    FOREIGN KEY (ID_Prodajna_jedinica) REFERENCES Prodajna_jedinica(ID),
    FOREIGN KEY (Komercijalni_naziv_Lek) REFERENCES Lek(Komercijalni_naziv),
    FOREIGN KEY (Serijski_broj_Recept) REFERENCES Recept(Serijski_broj),
    FOREIGN KEY (Maticni_broj_Farmaceut_Realizator) REFERENCES Farmaceut(Maticni_broj)
);
