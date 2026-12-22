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

using System;
using GalacticShrine.Enumeration;
using GalacticShrine.Exceptions;
using Xunit;
using EnvironnementGalactic = global::GalacticShrine.Systeme.Environnement;
using InfoEnvironnement = global::GalacticShrine.Systeme.InfoEnvironnement;

namespace GalacticShrine.Tests.Systeme;

public sealed class EnvironnementTests : IDisposable {

	private readonly string _NomVariable = $"GS_TEST_ENV_{Guid.NewGuid():N}";

	public void Dispose() {

		Environment.SetEnvironmentVariable(_NomVariable, null, EnvironmentVariableTarget.Process);
	}

	[Fact(DisplayName = "Definir Obtenir Existe | Avec Cible Processus | Fonctionne")]
	public void DefinirObtenirExiste_AvecCibleProcessus_Fonctionne() {

		EnvironnementGalactic.Definir(_NomVariable, "Valeur", EnvironnementCible.Processus);

		Assert.True(EnvironnementGalactic.Existe(_NomVariable));
		Assert.True(EnvironnementGalactic.ExisteEtNonVide(_NomVariable));
		Assert.Equal("Valeur", EnvironnementGalactic.Obtenir(_NomVariable));
	}

	[Fact(DisplayName = "Supprimer | Avec Cible Processus | Supprime La Variable")]
	public void Supprimer_AvecCibleProcessus_SupprimeLaVariable() {

		EnvironnementGalactic.Definir(_NomVariable, "Valeur", EnvironnementCible.Processus);

		EnvironnementGalactic.Supprimer(_NomVariable, EnvironnementCible.Processus);

		Assert.False(EnvironnementGalactic.Existe(_NomVariable));
		Assert.Null(EnvironnementGalactic.Obtenir(_NomVariable));
	}

	[Fact(DisplayName = "Obtenir Info | Avec Valeur Non Vide | Renseigne Toutes Les Informations")]
	public void ObtenirInfo_AvecValeurNonVide_RenseigneToutesLesInformations() {

		EnvironnementGalactic.Definir(_NomVariable, "Valeur", EnvironnementCible.Processus);

		InfoEnvironnement Info = EnvironnementGalactic.ObtenirInfo(_NomVariable, EnvironnementCible.Processus);

		Assert.Equal(_NomVariable, Info.Nom);
		Assert.Equal(EnvironnementCible.Processus, Info.Cible);
		Assert.True(Info.Existe);
		Assert.False(Info.EstVide);
		Assert.Equal("Valeur", Info.Valeur);
	}

	[Fact(DisplayName = "Obtenir Info | Avec Valeur Vide | Renseigne Valeur Vide Ou Absente")]
	public void ObtenirInfo_AvecValeurVide_RenseigneValeurVideOuAbsente() {

		EnvironnementGalactic.Definir(_NomVariable, string.Empty, EnvironnementCible.Processus);

		InfoEnvironnement Info = EnvironnementGalactic.ObtenirInfo(_NomVariable, EnvironnementCible.Processus);

		/*
		 * .NET 8 peut transformer une variable d'environnement de processus vide
		 * en variable absente, alors que .NET 9/10 peuvent conserver explicitement
		 * string.Empty. Le contrat stable de la classe GalacticShrine reste donc :
		 * - la variable est vide ou absente ;
		 * - elle n'est jamais considérée comme existante ET non vide ;
		 * - Info.EstVide vaut true dans les deux cas.
		 */
		Assert.Equal(_NomVariable, Info.Nom);
		Assert.Equal(EnvironnementCible.Processus, Info.Cible);
		Assert.True(Info.EstVide);
		Assert.True(Info.Valeur is null || Info.Valeur == string.Empty);
		Assert.False(EnvironnementGalactic.ExisteEtNonVide(_NomVariable));

		if(Info.Valeur is null) {

			Assert.False(Info.Existe);
		}
		else {

			Assert.True(Info.Existe);
		}
	}

	[Theory(DisplayName = "Methode De Lecture | Avec Nom Invalide | Leve Gs Argument Exception")]
	[InlineData(null)]
	[InlineData("")]
	[InlineData("   ")]
	public void MethodeDeLecture_AvecNomInvalide_LeveGsArgumentException(string? Nom) {

		Assert.Throws<GsArgumentException>(() => EnvironnementGalactic.Obtenir(Nom!));
	}

	[Fact(DisplayName = "Definir | Avec Cible Invalide | Leve Gs Argument Hors Limites Exception")]
	public void Definir_AvecCibleInvalide_LeveGsArgumentHorsLimitesException() {

		Assert.Throws<GsArgumentHorsLimitesException>(() => EnvironnementGalactic.Definir(_NomVariable, "Valeur", (EnvironnementCible)999));
	}
}
