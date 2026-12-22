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

using GalacticShrine.Interface;
using GalacticShrine.Stockage;

namespace GalacticShrine.Tests.Stockage;

[Collection("StockageSession")]
public sealed class SessionContratsTests {

  private const string CleValide = "1234567890ABCDEF";

  [Fact(DisplayName = "Session Contrats | Session | Implemente Stockage Session Interface")]
  public void Session_ImplementeStockageSessionInterface() {
    var session = new Session();

    Assert.IsAssignableFrom<StockageSessionInterface>(session);
  }

  [Fact(DisplayName = "Session | Charger Async | Sans Fichier Retourne Null")]
  public async Task Session_ChargerAsync_SansFichier_RetourneNull() {
    await ExecuterAvecSessionIsoleeAsync("GsSessionNoFileAsync", async () => {
      var session = new Session();

      string? resultat = await session.ChargerAsync(CleValide);

      Assert.Null(resultat);
    });
  }

  [Fact(DisplayName = "Session | Sauvegarder Async | Avec Jeton Annule Leve Operation Canceled Exception")]
  public async Task Session_SauvegarderAsync_AvecJetonAnnule_LeveOperationCanceledException() {
    await ExecuterAvecSessionIsoleeAsync("GsSessionSaveCancelled", async () => {
      var session = new Session();
      using var source = new CancellationTokenSource();
      source.Cancel();

      await Assert.ThrowsAsync<OperationCanceledException>(() => session.SauvegarderAsync("Donnees", CleValide, source.Token));
    });
  }

  [Fact(DisplayName = "Session | Charger Async | Avec Jeton Annule Leve Operation Canceled Exception")]
  public async Task Session_ChargerAsync_AvecJetonAnnule_LeveOperationCanceledException() {
    await ExecuterAvecSessionIsoleeAsync("GsSessionLoadCancelled", async () => {
      var session = new Session();
      await session.SauvegarderAsync("Donnees", CleValide);
      using var source = new CancellationTokenSource();
      source.Cancel();

      await Assert.ThrowsAsync<OperationCanceledException>(() => session.ChargerAsync(CleValide, source.Token));
    });
  }

  [Fact(DisplayName = "Session | Charger | Avec Fichier Iv Incomplet Leve Invalid Data Exception")]
  public void Session_Charger_AvecFichierIvIncomplet_LeveInvalidDataException() {
    ExecuterAvecSessionIsolee("GsSessionCorruptSync", () => {
      string dossier = ObtenirDossierSession(Session.Apps);
      Directory.CreateDirectory(dossier);
      string fichier = Path.Combine(dossier, Session.NomDeFichier + Session.Extension);
      File.WriteAllBytes(fichier, new byte[] { 1, 2, 3 });
      var session = new Session();

      Assert.Throws<InvalidDataException>(() => session.Charger(CleValide));
    });
  }

  [Fact(DisplayName = "Session | Apps Extension Nom De Fichier | Modifient Le Chemin De Stockage")]
  public void Session_AppsExtensionNomDeFichier_ModifientLeCheminDeStockage() {
    ExecuterAvecSessionIsolee("GsSessionCustomPath", () => {
      Session.Extension = ".gs-session";
      Session.NomDeFichier = "SessionCustom";
      var session = new Session();

      session.Sauvegarder("Contenu", CleValide);

      string fichier = Path.Combine(ObtenirDossierSession(Session.Apps), "SessionCustom.gs-session");
      Assert.True(File.Exists(fichier));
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
