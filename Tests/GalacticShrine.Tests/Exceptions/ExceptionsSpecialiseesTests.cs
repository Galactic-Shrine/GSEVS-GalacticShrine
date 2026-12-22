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

using System.Reflection;
using GalacticShrine.Exceptions;

namespace GalacticShrine.Tests.Exceptions;

public sealed class ExceptionsSpecialiseesTests {

  public static IEnumerable<object[]> TypesDExceptionsStandards() {
    yield return [typeof(GsException)];
    yield return [typeof(GsAccesNonAutoriseException)];
    yield return [typeof(GsCheminTropLongException)];
    yield return [typeof(GsFichierIntrouvableException)];
    yield return [typeof(GsFormatException)];
    yield return [typeof(GsNonSupportesException)];
    yield return [typeof(GsOperationNonValideException)];
    yield return [typeof(GsValidationException)];
  }

  [Theory(DisplayName = "Exceptions Specialisees | Constructeur Exception Interne Et Format | Utilise String Format Et Conserve L Exception Interne")]
  [MemberData(nameof(TypesDExceptionsStandards))]
  public void ConstructeurExceptionInterneEtFormat_UtiliseStringFormatEtConserveLExceptionInterne(Type TypeException) {
    ConstructorInfo? constructeur = TypeException.GetConstructor([typeof(Exception), typeof(string), typeof(object[])]);
    Assert.NotNull(constructeur);
    var interne = new InvalidOperationException("Interne");

    var exception = (Exception)constructeur!.Invoke([interne, "Erreur {0}", new object?[] { "GS" }]);

    Assert.Contains("Erreur GS", exception.Message);
    Assert.Same(interne, exception.InnerException);
  }

  [Fact(DisplayName = "Gs Fichier Introuvable Exception | Constructeur Avec Nom De Fichier | Expose File Name")]
  public void GsFichierIntrouvableException_ConstructeurAvecNomDeFichier_ExposeFileName() {
    var exception = new GsFichierIntrouvableException("Fichier absent", "config.ini");

    Assert.Equal("config.ini", exception.FileName);
    Assert.Contains("Fichier absent", exception.Message);
  }

  [Fact(DisplayName = "Gs Fichier Introuvable Exception | Constructeur Format Avec Nom De Fichier | Utilise String Format")]
  public void GsFichierIntrouvableException_ConstructeurFormatAvecNomDeFichier_UtiliseStringFormat() {
    var exception = new GsFichierIntrouvableException("Fichier {0} absent", "config.ini", "GsC");

    Assert.Equal("config.ini", exception.FileName);
    Assert.Contains("Fichier GsC absent", exception.Message);
  }

  [Fact(DisplayName = "Gs Fichier Introuvable Exception | Constructeur Format Avec Nom De Fichier Et Exception Interne | Conserve Les Informations")]
  public void GsFichierIntrouvableException_ConstructeurFormatAvecNomDeFichierEtExceptionInterne_ConserveLesInformations() {
    var interne = new InvalidOperationException("Interne");

    var exception = new GsFichierIntrouvableException("Fichier {0} absent", "config.ini", interne, "GsC");

    Assert.Equal("config.ini", exception.FileName);
    Assert.Contains("Fichier GsC absent", exception.Message);
    Assert.Same(interne, exception.InnerException);
  }

  [Fact(DisplayName = "Gs Argument Exception | Constructeur Format Parametre Exception Interne | Conserve Param Name Et Inner Exception")]
  public void GsArgumentException_ConstructeurFormatParametreExceptionInterne_ConserveParamNameEtInnerException() {
    var interne = new InvalidOperationException("Interne");

    var exception = new GsArgumentException("Parametre {0} invalide", "Chemin", interne, "Chemin");

    Assert.Equal("Chemin", exception.ParamName);
    Assert.Same(interne, exception.InnerException);
    Assert.Contains("Parametre Chemin invalide", exception.Message);
  }

  [Fact(DisplayName = "Gs Argument Hors Limites Exception | Constructeur Avec Format Et Limites | Expose Les Limites")]
  public void GsArgumentHorsLimitesException_ConstructeurAvecFormatEtLimites_ExposeLesLimites() {
    var exception = new GsArgumentHorsLimitesException("Valeur", 42, 0, 10, "Valeur {0} hors limites", 42);

    Assert.Equal("Valeur", exception.ParamName);
    Assert.Equal(42, exception.ActualValue);
    Assert.Equal(0, exception.LimiteMinimale);
    Assert.Equal(10, exception.LimiteMaximale);
    Assert.Contains("Valeur 42 hors limites", exception.Message);
  }
}
