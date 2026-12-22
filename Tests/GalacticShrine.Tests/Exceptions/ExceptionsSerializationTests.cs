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

using System.Runtime.Serialization;
using GalacticShrine.Exceptions;

namespace GalacticShrine.Tests.Exceptions;

public sealed class ExceptionsSerializationTests {

#pragma warning disable SYSLIB0050
#pragma warning disable SYSLIB0051
  [Fact(DisplayName = "Gs Argument Hors Limites Exception | Get Object Data | Serialise Les Limites")]
  public void GsArgumentHorsLimitesException_GetObjectData_SerialiseLesLimites() {
    var exception = new GsArgumentHorsLimitesException("Valeur", 11, 0, 10);
    var info = new SerializationInfo(typeof(GsArgumentHorsLimitesException), new FormatterConverter());

    exception.GetObjectData(info, new StreamingContext(StreamingContextStates.All));

    Assert.Equal(0, info.GetValue(nameof(GsArgumentHorsLimitesException.LimiteMinimale), typeof(object)));
    Assert.Equal(10, info.GetValue(nameof(GsArgumentHorsLimitesException.LimiteMaximale), typeof(object)));
  }
#pragma warning restore SYSLIB0051
#pragma warning restore SYSLIB0050

  [Fact(DisplayName = "Gs Argument Hors Limites Exception | Avec Valeurs Autorisees | Construit Un Message Lisible")]
  public void GsArgumentHorsLimitesException_AvecValeursAutorisees_ConstruitUnMessageLisible() {
    var exception = new GsArgumentHorsLimitesException("Mode", "C", new object?[] { "A", "B" });

    Assert.Equal("Mode", exception.ParamName);
    Assert.Equal("C", exception.ActualValue);
    Assert.Contains("A", exception.Message);
    Assert.Contains("B", exception.Message);
  }

  [Fact(DisplayName = "Gs Exception | Constructeur Format Avec Arguments Null | Ne Leve Pas Exception")]
  public void GsException_ConstructeurFormatAvecArgumentsNull_NeLevePasException() {
    var exception = new GsException("Message sans argument", (object?[]?)null!);

    Assert.Contains("Message sans argument", exception.Message);
  }

  [Fact(DisplayName = "Gs Exception | Constructeur Format Null Avec Arguments Null | Retourne Message Par Defaut")]
  public void GsException_ConstructeurFormatNullAvecArgumentsNull_RetourneMessageParDefaut() {
    var exception = new GsException(null, (object?[]?)null!);

    Assert.False(string.IsNullOrWhiteSpace(exception.Message));
  }
}
