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

using GalacticShrine;

namespace GalacticShrine.Tests.IO;

public sealed class FichierCatalogueTests {

  [Theory(DisplayName = "Fichier | Est Extension Dans Groupe | Retourne True Pour Extension Connue")]
  [InlineData("png", "Images")]
  [InlineData(".PNG", "images")]
  [InlineData("mp3", "Audio")]
  [InlineData("gsc", "Gs")]
  public void Fichier_EstExtensionDansGroupe_RetourneTruePourExtensionConnue(string extension, string groupe) {
    Assert.True(Fichier.EstExtensionDansGroupe(extension, groupe));
  }

  [Theory(DisplayName = "Fichier | Est Extension Dans Groupe | Retourne False Pour Extension Absente Ou Groupe Inconnu")]
  [InlineData("png", "Audio")]
  [InlineData("inconnu", "Images")]
  [InlineData("png", "GroupeInexistant")]
  public void Fichier_EstExtensionDansGroupe_RetourneFalsePourExtensionAbsenteOuGroupeInconnu(string extension, string groupe) {
    Assert.False(Fichier.EstExtensionDansGroupe(extension, groupe));
  }

  [Theory(DisplayName = "Fichier | Trouver Premier Groupe Pour Extension | Retourne Le Bon Groupe")]
  [InlineData("png", "Images")]
  [InlineData(".wav", "Audio")]
  [InlineData("JSON", "Config")]
  [InlineData("gscc", "Gs")]
  public void Fichier_TrouverPremierGroupePourExtension_RetourneLeBonGroupe(string extension, string groupeAttendu) {
    string? groupe = Fichier.TrouverPremierGroupePourExtension(extension);

    Assert.Equal(groupeAttendu, groupe);
  }

  [Fact(DisplayName = "Fichier | Trouver Premier Groupe Pour Extension | Retourne Null Si Absent")]
  public void Fichier_TrouverPremierGroupePourExtension_RetourneNullSiAbsent() {
    Assert.Null(Fichier.TrouverPremierGroupePourExtension("extension-inconnue"));
  }

  [Theory(DisplayName = "Fichier | Est Extension Dans Groupe | Avec Extension Vide Leve Argument Exception")]
  [InlineData("")]
  [InlineData("   ")]
  public void Fichier_EstExtensionDansGroupe_AvecExtensionVide_LeveArgumentException(string extension) {
    Assert.Throws<ArgumentException>(() => Fichier.EstExtensionDansGroupe(extension, "Images"));
  }

  [Fact(DisplayName = "Fichier | Trouver Premier Groupe Pour Extension | Avec Extension Vide Leve Argument Exception")]
  public void Fichier_TrouverPremierGroupePourExtension_AvecExtensionVide_LeveArgumentException() {
    Assert.Throws<ArgumentException>(() => Fichier.TrouverPremierGroupePourExtension("   "));
  }
}
