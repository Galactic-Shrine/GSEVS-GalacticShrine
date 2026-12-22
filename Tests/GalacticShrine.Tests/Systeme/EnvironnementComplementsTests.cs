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

using GalacticShrine.Enumeration;
using EnvironnementGalactic = global::GalacticShrine.Systeme.Environnement;
using InfoEnvironnement = global::GalacticShrine.Systeme.InfoEnvironnement;

namespace GalacticShrine.Tests.Systeme;

public sealed class EnvironnementComplementsTests : IDisposable {

  private readonly string _NomVariable = $"GS_TEST_ENV_{Guid.NewGuid():N}";

  public void Dispose() {
    Environment.SetEnvironmentVariable(_NomVariable, null, EnvironmentVariableTarget.Process);
  }

  [Fact(DisplayName = "Existe Et Non Vide | Avec Valeur Vide | Retourne False")]
  public void ExisteEtNonVide_AvecValeurVide_RetourneFalse() {
    EnvironnementGalactic.Definir(_NomVariable, string.Empty, EnvironnementCible.Processus);

    Assert.False(EnvironnementGalactic.ExisteEtNonVide(_NomVariable, EnvironnementCible.Processus));
  }

  [Fact(DisplayName = "Existe Et Non Vide | Avec Valeur Non Vide | Retourne True")]
  public void ExisteEtNonVide_AvecValeurNonVide_RetourneTrue() {
    EnvironnementGalactic.Definir(_NomVariable, "Valeur", EnvironnementCible.Processus);

    Assert.True(EnvironnementGalactic.ExisteEtNonVide(_NomVariable, EnvironnementCible.Processus));
  }

  [Fact(DisplayName = "Obtenir Info | Avec Variable Absente | Renseigne Existe False Et Est Vide True")]
  public void ObtenirInfo_AvecVariableAbsente_RenseigneExisteFalseEtEstVideTrue() {
    EnvironnementGalactic.Supprimer(_NomVariable, EnvironnementCible.Processus);

    InfoEnvironnement info = EnvironnementGalactic.ObtenirInfo(_NomVariable, EnvironnementCible.Processus);

    Assert.Equal(_NomVariable, info.Nom);
    Assert.Equal(EnvironnementCible.Processus, info.Cible);
    Assert.False(info.Existe);
    Assert.True(info.EstVide);
    Assert.Null(info.Valeur);
  }
}
