/**
 * Copyright © 2017-2026, Galactic-Shrine - All Rights Reserved.
 * Copyright © 2017-2026, Galactic-Shrine - Tous droits réservés.
 * 
 * Mozilla Public License 2.0 / Licence Publique Mozilla 2.0
 *
 * This Source Code Form is subject to the terms of the Mozilla Public License, v. 2.0.
 * If a copy of the MPL was not distributed with this file, You can obtain one at https://mozilla.org/MPL/2.0/.
 * Modifications to this file must be shared under the same Mozilla Public License, v. 2.0.
 *
 * Cette Forme de Code Source est soumise aux termes de la Licence Publique Mozilla, version 2.0.
 * Si une copie de la MPL ne vous a pas été distribuée avec ce fichier, vous pouvez en obtenir une à l'adresse suivante : https://mozilla.org/MPL/2.0/.
 * Les modifications apportées à ce fichier doivent être partagées sous la même Licence Publique Mozilla, v. 2.0.
 **/

using System.Security.Cryptography;
using GalacticShrine.Stockage;

namespace GalacticShrine.Tests.Stockage;

[Collection("StockageSession")]
public sealed class SessionTests {

  private const string CleValide = "1234567890ABCDEF";

  [Fact(DisplayName = "Session | Sauvegarder Puis Charger | Retourne Les Donnees")]
  public void Session_SauvegarderPuisCharger_RetourneLesDonnees() {
    ExecuterAvecSessionIsolee("GsSessionSync", () => {
      var session = new Session();

      session.Sauvegarder("Donnees sensibles", CleValide);
      string? resultat = session.Charger(CleValide);

      Assert.Equal("Donnees sensibles", resultat);
    });
  }

  [Fact(DisplayName = "Session | Sauvegarder Async Puis Charger Async | Retourne Les Donnees")]
  public async Task Session_SauvegarderAsyncPuisChargerAsync_RetourneLesDonnees() {
    await ExecuterAvecSessionIsoleeAsync("GsSessionAsync", async () => {
      var session = new Session();

      await session.SauvegarderAsync("Donnees async", CleValide);
      string? resultat = await session.ChargerAsync(CleValide);

      Assert.Equal("Donnees async", resultat);
    });
  }

  [Fact(DisplayName = "Session | Sauvegarder | Cree Le Dossier Si Absent")]
  public void Session_Sauvegarder_CreeLeDossierSiAbsent() {
    ExecuterAvecSessionIsolee("GsSessionFolder", () => {
      var session = new Session();
      string dossier = ObtenirDossierSession(Session.Apps);
      Assert.False(Directory.Exists(dossier));

      session.Sauvegarder("Contenu", CleValide);

      Assert.True(Directory.Exists(dossier));
      Assert.True(File.Exists(Path.Combine(dossier, Session.NomDeFichier + Session.Extension)));
    });
  }

  [Fact(DisplayName = "Session | Charger Avec Mauvaise Cle | Leve Exception Cryptographique")]
  public void Session_ChargerAvecMauvaiseCle_LeveExceptionCryptographique() {
    ExecuterAvecSessionIsolee("GsSessionWrongKey", () => {
      var session = new Session();
      session.Sauvegarder("Secret", CleValide);

      Assert.ThrowsAny<CryptographicException>(() => session.Charger("FEDCBA0987654321"));
    });
  }

  [Fact(DisplayName = "Session | Charger Async Avec Fichier Corrompu | Leve Invalid Data Exception")]
  public async Task Session_ChargerAsyncAvecFichierCorrompu_LeveInvalidDataException() {
    await ExecuterAvecSessionIsoleeAsync("GsSessionCorrupt", async () => {
      string dossier = ObtenirDossierSession(Session.Apps);
      Directory.CreateDirectory(dossier);
      string fichier = Path.Combine(dossier, Session.NomDeFichier + Session.Extension);
      await File.WriteAllBytesAsync(fichier, [1, 2, 3]);

      var session = new Session();

      await Assert.ThrowsAsync<InvalidDataException>(() => session.ChargerAsync(CleValide));
    });
  }

  [Fact(DisplayName = "Session | Sauvegarder Avec Donnees Null | Leve Argument Null Exception")]
  public void Session_SauvegarderAvecDonneesNull_LeveArgumentNullException() {
    ExecuterAvecSessionIsolee("GsSessionNullData", () => {
      var session = new Session();

      Assert.Throws<ArgumentNullException>(() => session.Sauvegarder(null!, CleValide));
    });
  }

  private static void ExecuterAvecSessionIsolee(string prefixe, Action action) {
    string ancienApps = Session.Apps;
    string ancienneExtension = Session.Extension;
    string ancienNom = Session.NomDeFichier;
    string apps = prefixe + "_" + Guid.NewGuid().ToString("N");

    try {
      Session.Apps = apps;
      Session.Extension = ".dat";
      Session.NomDeFichier = "Session";
      action();
    }
    finally {
      Nettoyer(apps);
      Session.Apps = ancienApps;
      Session.Extension = ancienneExtension;
      Session.NomDeFichier = ancienNom;
    }
  }

  private static async Task ExecuterAvecSessionIsoleeAsync(string prefixe, Func<Task> action) {
    string ancienApps = Session.Apps;
    string ancienneExtension = Session.Extension;
    string ancienNom = Session.NomDeFichier;
    string apps = prefixe + "_" + Guid.NewGuid().ToString("N");

    try {
      Session.Apps = apps;
      Session.Extension = ".dat";
      Session.NomDeFichier = "Session";
      await action();
    }
    finally {
      Nettoyer(apps);
      Session.Apps = ancienApps;
      Session.Extension = ancienneExtension;
      Session.NomDeFichier = ancienNom;
    }
  }

  private static string ObtenirDossierSession(string apps) {
    string roaming = (string)global::GalacticShrine.GalacticShrine.Repertoire["Roaming"];
    return Path.Combine(roaming, apps);
  }

  private static void Nettoyer(string apps) {
    string dossier = ObtenirDossierSession(apps);

    if(Directory.Exists(dossier)) {
      Directory.Delete(dossier, recursive: true);
    }
  }
}
