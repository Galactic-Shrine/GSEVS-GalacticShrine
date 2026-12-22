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

using GalacticShrine.Stockage;

namespace GalacticShrine.Tests.Stockage;

[Collection("StockageSession")]
public sealed class GroupeEtCatalogueTests {

  [Fact(DisplayName = "Groupe Et Catalogue | Groupe | Constructeur Expose Nom Et Elements")]
  public void Groupe_ConstructeurExposeNomEtElements() {
    var groupe = new Groupe("Images", ".png", ".jpg");
    Assert.Equal("Images", groupe.Noms);
    Assert.Equal(2, groupe.Compter);
    Assert.Equal(".png", groupe[0]);
    Assert.Equal(".jpg", groupe[^1]);
    Assert.Equal("Images", groupe.ToString());
  }

  [Fact(DisplayName = "Groupe | Contient | Est Insensible ALa Casse")]
  public void Groupe_Contient_EstInsensibleALaCasse() {
    var groupe = new Groupe("Images", ".PNG", ".JPG");
    Assert.True(groupe.Contient(".png"));
    Assert.True(groupe.Contient(".jpg"));
    Assert.False(groupe.Contient(".gif"));
  }

  [Fact(DisplayName = "Groupe Et Catalogue | Catalogue | Recherche Les Groupes Sans Tenir Compte De La Casse")]
  public void Catalogue_RechercheLesGroupesSansTenirCompteDeLaCasse() {
    var images = new Groupe("Images", ".png");
    var catalogue = new Catalogue(new Dictionary<string, Groupe> { ["Images"] = images });
    Assert.Equal(1, catalogue.Compter);
    Assert.True(catalogue.ContientLeGroupe("images"));
    Assert.Same(images, catalogue["IMAGES"]);
  }

  [Fact(DisplayName = "Catalogue | Essayer Obtenir Groupe | Retourne False Si Absent")]
  public void Catalogue_EssayerObtenirGroupe_RetourneFalseSiAbsent() {
    var catalogue = new Catalogue(new Dictionary<string, Groupe> { ["Images"] = new Groupe("Images", ".png") });
    Assert.False(catalogue.EssayerObtenirGroupe("Documents", out var groupe));
    Assert.Null(groupe);
  }

  [Fact(DisplayName = "Session | Avec Cle Invalide | Leve Argument Exception")]
  public void Session_AvecCleInvalide_LeveArgumentException() {
    var session = new Session();
    Assert.Throws<ArgumentException>(() => session.Sauvegarder("Donnees", "trop-court"));
  }

  [Fact(DisplayName = "Session | Charger Sans Fichier | Retourne Null")]
  public void Session_ChargerSansFichier_RetourneNull() {
    string ancienApps = Session.Apps;
    string ancienNom = Session.NomDeFichier;
    try {
      Session.Apps = "GsTests_" + Guid.NewGuid().ToString("N");
      Session.NomDeFichier = "Session";
      var session = new Session();
      Assert.Null(session.Charger("1234567890ABCDEF"));
    }
    finally {
      Session.Apps = ancienApps;
      Session.NomDeFichier = ancienNom;
    }
  }
}
