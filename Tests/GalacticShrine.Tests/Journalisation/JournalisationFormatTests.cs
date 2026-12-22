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
using GalacticShrine.Tests.Shared;
using JournalisationGalactic = global::GalacticShrine.GsP.Journalisation;

namespace GalacticShrine.Tests.Journalisation;

public sealed class JournalisationFormatTests {

  [Fact(DisplayName = "Journalisation Format | Un Fichier Par Jour True | Cree Un Fichier Avec La Date Du Jour")]
  public void UnFichierParJourTrue_CreeUnFichierAvecLaDateDuJour() {
    using var repertoire = new RepertoireTemporaire(nameof(UnFichierParJourTrue_CreeUnFichierAvecLaDateDuJour));
    var journal = new JournalisationGalactic(repertoire.Chemin, "journal", UnParJour: true);
    string date = DateTime.Now.ToString("yyyyMMdd", System.Globalization.CultureInfo.InvariantCulture);

    journal.Info("Message date");

    Assert.True(File.Exists(repertoire.Combiner($"journal.{date}.log")));
  }

  [Fact(DisplayName = "Journalisation Format | Un Fichier Par Jour False | Garde Un Nom Fixe")]
  public void UnFichierParJourFalse_GardeUnNomFixe() {
    using var repertoire = new RepertoireTemporaire(nameof(UnFichierParJourFalse_GardeUnNomFixe));
    var journal = new JournalisationGalactic(repertoire.Chemin, "journal", UnParJour: false);

    journal.Info("Message fixe");

    Assert.True(File.Exists(repertoire.Combiner("journal.log")));
  }

  [Fact(DisplayName = "Journalisation Format | Horodatage | Personnalise Le Format Du Datage")]
  public void Horodatage_PersonnaliseLeFormatDuDatage() {
    using var repertoire = new RepertoireTemporaire(nameof(Horodatage_PersonnaliseLeFormatDuDatage));
    var journal = new JournalisationGalactic(repertoire.Chemin, "journal", UnParJour: false) {
      Horodatage = "yyyy"
    };

    journal.Info("Message horodate");

    string contenu = File.ReadAllText(repertoire.Combiner("journal.log"));
    Assert.StartsWith("[" + DateTime.Now.ToString("yyyy", System.Globalization.CultureInfo.InvariantCulture) + "]", contenu);
    Assert.Contains("[Info] Message horodate", contenu);
  }

  [Fact(DisplayName = "Journalisation Format | Horodatage Vide | Retablit Le Format Par Defaut")]
  public void HorodatageVide_RetablitLeFormatParDefaut() {
    using var repertoire = new RepertoireTemporaire(nameof(HorodatageVide_RetablitLeFormatParDefaut));
    var journal = new JournalisationGalactic(repertoire.Chemin, "journal", UnParJour: false) {
      Horodatage = "yyyy"
    };

    journal.Horodatage = "   ";
    journal.Info("Message defaut");

    string contenu = File.ReadAllText(repertoire.Combiner("journal.log"));
    Assert.StartsWith("[" + DateTime.Now.ToString("dd-MM-yyyy", System.Globalization.CultureInfo.InvariantCulture), contenu);
  }

  [Theory(DisplayName = "Message | Avec Niveau | Ecrit Le Niveau Attendu")]
  [InlineData(Journalisations.Autre, "Message autre")]
  [InlineData(Journalisations.Avertissement, "[Avertissement] Message autre")]
  [InlineData(Journalisations.Erreur, "[Erreur] Message autre")]
  [InlineData(Journalisations.Succes, "[Succes] Message autre")]
  public void Message_AvecNiveau_EcritLeNiveauAttendu(Journalisations niveau, string fragmentAttendu) {
    using var repertoire = new RepertoireTemporaire(nameof(Message_AvecNiveau_EcritLeNiveauAttendu));
    var journal = new JournalisationGalactic(repertoire.Chemin, "journal", UnParJour: false);

    journal.Message(niveau, "Message autre");

    string contenu = File.ReadAllText(repertoire.Combiner("journal.log"));
    Assert.Contains(fragmentAttendu, contenu);
  }

  [Fact(DisplayName = "Message | Avec Niveau Personnalise | Ecrit Le Type Personnalise")]
  public void Message_AvecNiveauPersonnalise_EcritLeTypePersonnalise() {
    using var repertoire = new RepertoireTemporaire(nameof(Message_AvecNiveauPersonnalise_EcritLeTypePersonnalise));
    var journal = new JournalisationGalactic(repertoire.Chemin, "journal", UnParJour: false);

    journal.Message(Journalisations.Personnalise, "Message", TypePersonnalise: "SECURITE");

    string contenu = File.ReadAllText(repertoire.Combiner("journal.log"));
    Assert.Contains("[SECURITE] Message", contenu);
  }

  [Fact(DisplayName = "Message | Avec Sous Niveau | Ecrit Le Sous Niveau")]
  public void Message_AvecSousNiveau_EcritLeSousNiveau() {
    using var repertoire = new RepertoireTemporaire(nameof(Message_AvecSousNiveau_EcritLeSousNiveau));
    var journal = new JournalisationGalactic(repertoire.Chemin, "journal", UnParJour: false);

    journal.Message(Journalisations.Info, "Valeur", SousNiveau: "Config");

    string contenu = File.ReadAllText(repertoire.Combiner("journal.log"));
    Assert.Contains("[Info] [Config] Valeur", contenu);
  }
}
