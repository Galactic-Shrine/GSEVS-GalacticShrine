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

public sealed class ExceptionsConstructeursTests {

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

  [Theory(DisplayName = "Exceptions Constructeurs | Constructeur Vide | Retourne Un Message Non Vide")]
  [MemberData(nameof(TypesDExceptionsStandards))]
  public void ConstructeurVide_RetourneUnMessageNonVide(Type TypeException) {
    var exception = (Exception)Activator.CreateInstance(TypeException)!;
    Assert.False(string.IsNullOrWhiteSpace(exception.Message));
  }

  [Theory(DisplayName = "Exceptions Constructeurs | Constructeur Message | Utilise Le Message")]
  [MemberData(nameof(TypesDExceptionsStandards))]
  public void ConstructeurMessage_UtiliseLeMessage(Type TypeException) {
    var exception = (Exception)Activator.CreateInstance(TypeException, "Message personnalise")!;
    Assert.Contains("Message personnalise", exception.Message);
  }

  [Theory(DisplayName = "Exceptions Constructeurs | Constructeur Format | Utilise String Format")]
  [MemberData(nameof(TypesDExceptionsStandards))]
  public void ConstructeurFormat_UtiliseStringFormat(Type TypeException) {
    var constructeur = TypeException.GetConstructor([typeof(string), typeof(object[])]);
    Assert.NotNull(constructeur);
    var exception = (Exception)constructeur!.Invoke(["Erreur {0}", new object?[] { "GS" }]);
    Assert.Contains("Erreur GS", exception.Message);
  }

  [Theory(DisplayName = "Exceptions Constructeurs | Constructeur Message Et Exception Interne | Conserve L Exception Interne")]
  [MemberData(nameof(TypesDExceptionsStandards))]
  public void ConstructeurMessageEtExceptionInterne_ConserveLExceptionInterne(Type TypeException) {
    var constructeur = TypeException.GetConstructor([typeof(string), typeof(Exception)]);
    Assert.NotNull(constructeur);
    var interne = new InvalidOperationException("Interne");
    var exception = (Exception)constructeur!.Invoke(["Message", interne]);
    Assert.Same(interne, exception.InnerException);
  }

  [Fact(DisplayName = "Gs Argument Exception | Constructeur Avec Parametre | Expose Param Name")]
  public void GsArgumentException_ConstructeurAvecParametre_ExposeParamName() {
    var exception = new GsArgumentException("Message", "Parametre");
    Assert.Equal("Parametre", exception.ParamName);
    Assert.Contains("Message", exception.Message);
  }

  [Fact(DisplayName = "Gs Argument Exception | Constructeur Format | Utilise String Format")]
  public void GsArgumentException_ConstructeurFormat_UtiliseStringFormat() {
    var exception = new GsArgumentException("Erreur {0}", "Parametre", "GS");
    Assert.Equal("Parametre", exception.ParamName);
    Assert.Contains("Erreur GS", exception.Message);
  }

  [Fact(DisplayName = "Gs Argument Exception | Avec Exception Interne | Conserve L Exception Interne")]
  public void GsArgumentException_AvecExceptionInterne_ConserveLExceptionInterne() {
    var interne = new InvalidOperationException("Interne");
    var exception = new GsArgumentException("Message", "Parametre", interne);
    Assert.Same(interne, exception.InnerException);
    Assert.Equal("Parametre", exception.ParamName);
  }

  [Fact(DisplayName = "Gs Argument Hors Limites Exception | Avec Limites | Expose Les Limites")]
  public void GsArgumentHorsLimitesException_AvecLimites_ExposeLesLimites() {
    var exception = new GsArgumentHorsLimitesException("Valeur", 11, 0, 10);
    Assert.Equal("Valeur", exception.ParamName);
    Assert.Equal(11, exception.ActualValue);
    Assert.Equal(0, exception.LimiteMinimale);
    Assert.Equal(10, exception.LimiteMaximale);
  }

  [Fact(DisplayName = "Gs Argument Hors Limites Exception | Avec Format | Utilise String Format")]
  public void GsArgumentHorsLimitesException_AvecFormat_UtiliseStringFormat() {
    var exception = new GsArgumentHorsLimitesException("Valeur", 11, "Erreur {0}", new object?[] { "GS" });
    Assert.Contains("Erreur GS", exception.Message);
  }
}
