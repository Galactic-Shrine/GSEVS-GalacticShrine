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
using System.IO;
using JournalisationGalactic = global::GalacticShrine.GsP.Journalisation;
using GalacticShrine.Tests.Shared;
using Xunit;

namespace GalacticShrine.Tests.Journalisation;

public sealed class JournalisationTests {

	[Fact(DisplayName = "Journalisation | Info | Cree Le Fichier Et Ecrit Le Message")]
	public void Info_CreeLeFichierEtEcritLeMessage() {

		using var Repertoire = new RepertoireTemporaire(nameof(Info_CreeLeFichierEtEcritLeMessage));
		var Journal = new JournalisationGalactic(Repertoire.Chemin, "journal", UnParJour: false);

		Journal.Info("Message de test");

		string CheminJournal = Repertoire.Combiner("journal.log");
		Assert.True(File.Exists(CheminJournal));

		string Contenu = File.ReadAllText(CheminJournal);
		Assert.Contains("[Info] Message de test", Contenu);
	}

	[Fact(DisplayName = "Journalisation | Plusieurs Messages | Ajoute Les Lignes Dans Le Meme Fichier")]
	public void PlusieursMessages_AjouteLesLignesDansLeMemeFichier() {

		using var Repertoire = new RepertoireTemporaire(nameof(PlusieursMessages_AjouteLesLignesDansLeMemeFichier));
		var Journal = new JournalisationGalactic(Repertoire.Chemin, "journal", UnParJour: false);

		Journal.Info("Premier message");
		Journal.Erreur("Deuxieme message");

		string Contenu = File.ReadAllText(Repertoire.Combiner("journal.log"));

		Assert.Contains("[Info] Premier message", Contenu);
		Assert.Contains("[Erreur] Deuxieme message", Contenu);
	}

	[Fact(DisplayName = "Journalisation | Message Avec Sous Niveau | Ecrit Le Sous Niveau")]
	public void MessageAvecSousNiveau_EcritLeSousNiveau() {

		using var Repertoire = new RepertoireTemporaire(nameof(MessageAvecSousNiveau_EcritLeSousNiveau));
		var Journal = new JournalisationGalactic(Repertoire.Chemin, "journal", UnParJour: false);

		Journal.Avertissement("Configuration", "Valeur manquante");

		string Contenu = File.ReadAllText(Repertoire.Combiner("journal.log"));
		Assert.Contains("[Avertissement] [Configuration] Valeur manquante", Contenu);
	}

	[Fact(DisplayName = "Journalisation | Personnalise | Ecrit Le Type Personnalise")]
	public void Personnalise_EcritLeTypePersonnalise() {

		using var Repertoire = new RepertoireTemporaire(nameof(Personnalise_EcritLeTypePersonnalise));
		var Journal = new JournalisationGalactic(Repertoire.Chemin, "journal", UnParJour: false);

		Journal.Personnalise("SECURITE", "Cle refusee");

		string Contenu = File.ReadAllText(Repertoire.Combiner("journal.log"));
		Assert.Contains("[SECURITE] Cle refusee", Contenu);
	}

	[Fact(DisplayName = "Extension | Vide | Retablit Extension Log")]
	public void Extension_Vide_RetablitExtensionLog() {

		using var Repertoire = new RepertoireTemporaire(nameof(Extension_Vide_RetablitExtensionLog));
		var Journal = new JournalisationGalactic(Repertoire.Chemin, "journal", UnParJour: false) {
			Extension = string.Empty
		};

		Journal.Succes("Operation terminee");

		Assert.True(File.Exists(Repertoire.Combiner("journal.log")));
	}

	[Fact(DisplayName = "Journalisation | Ecrire Sans Nom De Fichier | Leve Invalid Operation Exception")]
	public void EcrireSansNomDeFichier_LeveInvalidOperationException() {

		using var Repertoire = new RepertoireTemporaire(nameof(EcrireSansNomDeFichier_LeveInvalidOperationException));
		var Journal = new JournalisationGalactic(CheminDuDossier: Repertoire.Chemin, NomDuFichier: null!, UnParJour: false);

		Assert.Throws<InvalidOperationException>(() => Journal.Info("Message"));
	}

	[Fact(DisplayName = "Journalisation | Message Vide | Leve Argument Exception")]
	public void MessageVide_LeveArgumentException() {

		using var Repertoire = new RepertoireTemporaire(nameof(MessageVide_LeveArgumentException));
		var Journal = new JournalisationGalactic(Repertoire.Chemin, "journal", UnParJour: false);

		Assert.Throws<ArgumentException>(() => Journal.Info("   "));
	}

	[Fact(DisplayName = "Journalisation | Proprietes Chemin Et Nom | Refusent Les Valeurs Vides")]
	public void ProprietesCheminEtNom_RefusentLesValeursVides() {

		var Journal = new JournalisationGalactic();

		Assert.Throws<ArgumentException>(() => Journal.Chemin = "   ");
		Assert.Throws<ArgumentException>(() => Journal.Nom = "   ");
	}
}
