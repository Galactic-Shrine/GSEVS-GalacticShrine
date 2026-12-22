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
public sealed class StockageComplementsTests {

  [Fact(DisplayName = "Groupe | Indexeur Index Depuis La Fin | Retourne Le Dernier Element")]
  public void Groupe_IndexeurIndexDepuisLaFin_RetourneLeDernierElement() {
    var groupe = new Groupe("Images", ".png", ".jpg", ".webp");

    Assert.Equal(".webp", groupe[^1]);
  }

  [Fact(DisplayName = "Groupe | Indexeur Range | Retourne La Plage Demandee")]
  public void Groupe_IndexeurRange_RetourneLaPlageDemandee() {
    var groupe = new Groupe("Images", ".png", ".jpg", ".webp");

    string[] resultat = groupe[1..];

    Assert.Equal(new[] { ".jpg", ".webp" }, resultat);
  }

  [Theory(DisplayName = "Groupe | Constructeur Avec Nom Vide | Leve Argument Exception")]
  [InlineData(null)]
  [InlineData("")]
  public void Groupe_ConstructeurAvecNomVide_LeveArgumentException(string? nom) {
    Assert.ThrowsAny<ArgumentException>(() => new Groupe(nom!, ".png"));
  }

  [Fact(DisplayName = "Groupe | Constructeur Avec Elements Null | Leve Argument Null Exception")]
  public void Groupe_ConstructeurAvecElementsNull_LeveArgumentNullException() {
    Assert.Throws<ArgumentNullException>(() => new Groupe("Images", (string[])null!));
  }

  [Fact(DisplayName = "Catalogue | Nom Du Groupe Et Groupes | Retournent Les Valeurs")]
  public void Catalogue_NomDuGroupeEtGroupes_RetournentLesValeurs() {
    var images = new Groupe("Images", ".png");
    var audio = new Groupe("Audio", ".mp3");
    var catalogue = new Catalogue(new Dictionary<string, Groupe> {
      ["Images"] = images,
      ["Audio"] = audio
    });

    Assert.Contains("Images", catalogue.NomDuGroupe);
    Assert.Contains("Audio", catalogue.NomDuGroupe);
    Assert.Contains(images, catalogue.Groupes);
    Assert.Contains(audio, catalogue.Groupes);
  }

  [Fact(DisplayName = "Catalogue | Indexeur Avec Groupe Absent | Leve Key Not Found Exception")]
  public void Catalogue_IndexeurAvecGroupeAbsent_LeveKeyNotFoundException() {
    var catalogue = new Catalogue(new Dictionary<string, Groupe> { ["Images"] = new Groupe("Images", ".png") });

    Assert.Throws<KeyNotFoundException>(() => catalogue["Documents"]);
  }

  [Fact(DisplayName = "Catalogue | Constructeur Avec Groupe Null | Leve Argument Exception")]
  public void Catalogue_ConstructeurAvecGroupeNull_LeveArgumentException() {
    var groupes = new Dictionary<string, Groupe> { ["Images"] = null! };

    Assert.Throws<ArgumentException>(() => new Catalogue(groupes));
  }

  [Fact(DisplayName = "Session | Charger Avec Cle Null | Leve Argument Null Exception")]
  public void Session_ChargerAvecCleNull_LeveArgumentNullException() {
    var session = new Session();

    Assert.Throws<ArgumentNullException>(() => session.Charger(null!));
  }

  [Fact(DisplayName = "Session | Charger Async Avec Cle Null | Leve Argument Null Exception")]
  public async Task Session_ChargerAsyncAvecCleNull_LeveArgumentNullException() {
    var session = new Session();

    await Assert.ThrowsAsync<ArgumentNullException>(() => session.ChargerAsync(null!));
  }
}
