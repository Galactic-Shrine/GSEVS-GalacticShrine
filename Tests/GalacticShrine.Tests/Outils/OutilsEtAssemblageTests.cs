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
using GalacticShrine;
using GalacticShrine.Enumeration;
using GalacticShrine.Outils;

namespace GalacticShrine.Tests.Outils;

public sealed class OutilsEtAssemblageTests {

  [Fact(DisplayName = "OS | Obtenir Id Courantes | Est Coherent Avec Les Booleens Plateforme")]
  public void OS_ObtenirIdCourantes_EstCoherentAvecLesBooleensPlateforme() {
    SystemeExploitation systeme = OS.ObtenirIdCourantes;

    if(OS.EstWin) {
      Assert.Equal(SystemeExploitation.Windows, systeme);
      Assert.Equal("Windows", OS.ObtenirNomCourantes);
    }
    else if(OS.EstOsx) {
      Assert.Equal(SystemeExploitation.Mac, systeme);
      Assert.Equal("macOS", OS.ObtenirNomCourantes);
    }
    else if(OS.EstGnu) {
      Assert.Equal(SystemeExploitation.Linux, systeme);
      Assert.Equal("Linux", OS.ObtenirNomCourantes);
    }
    else {
      Assert.Equal(SystemeExploitation.Inconnu, systeme);
      Assert.Equal("Inconnu", OS.ObtenirNomCourantes);
    }
  }

  [Fact(DisplayName = "Outils Et Assemblage | Windows Theme Assistant | Retourne Des Valeurs Connues")]
  public void WindowsThemeAssistant_RetourneDesValeursConnues() {
    string themeApp = WindowsThemeAssistant.ObtenirThemeAppText();
    string themeSystem = WindowsThemeAssistant.ObtenirThemeSystemText();
    int themeAppId = WindowsThemeAssistant.ObtenirThemeAppId();
    int themeSystemId = WindowsThemeAssistant.ObtenirThemeSystemId();

    Assert.True(Enum.TryParse<WindowsTheme>(themeApp, out _));
    Assert.True(Enum.TryParse<WindowsTheme>(themeSystem, out _));
    Assert.True(Enum.IsDefined(typeof(WindowsTheme), themeAppId));
    Assert.True(Enum.IsDefined(typeof(WindowsTheme), themeSystemId));

    if(!OperatingSystem.IsWindows() && !OperatingSystem.IsLinux() && !OperatingSystem.IsMacOS()) {
      Assert.Equal(nameof(WindowsTheme.Inconnu), themeApp);
      Assert.Equal(nameof(WindowsTheme.Inconnu), themeSystem);
    }
  }

  [Fact(DisplayName = "Assemblage Reference | Obtenir L Emplacement D Origine | Retourne Le Chemin De L Assemblage")]
  public void AssemblageReference_ObtenirLEmplacementDOrigine_RetourneLeCheminDeLAssemblage() {
    Assembly assemblage = typeof(global::GalacticShrine.GalacticShrine).Assembly;

    string chemin = AssemblageReference.ObtenirL_EmplacementD_Origine(assemblage);

    Assert.Equal(assemblage.Location, chemin);
    Assert.True(Path.IsPathFullyQualified(chemin));
  }

  [Fact(DisplayName = "Assemblage Reference | Obtenir L Entreprise | Retourne Null Ou Une Valeur Non Vide")]
  public void AssemblageReference_ObtenirLEntreprise_RetourneNullOuUneValeurNonVide() {
    string? entreprise = AssemblageReference.ObtenirL_Entreprise(typeof(global::GalacticShrine.GalacticShrine).Assembly);

    Assert.True(entreprise is null || entreprise.Length > 0);
  }

  [Fact(DisplayName = "Galactic Shrine | Repertoire | Est Insensible ALa Casse")]
  public void GalacticShrine_Repertoire_EstInsensibleALaCasse() {
    Assert.True(global::GalacticShrine.GalacticShrine.Repertoire.ContainsKey("racine"));
    Assert.Same(
      global::GalacticShrine.GalacticShrine.Repertoire["Racine"],
      global::GalacticShrine.GalacticShrine.Repertoire["racine"]);
  }

  [Fact(DisplayName = "Galactic Shrine | Obtenir Le Dossier | Retourne Un Dossier Reference Pour Cle Dossier")]
  public void GalacticShrine_ObtenirLeDossier_RetourneUnDossierReferencePourCleDossier() {
    DossierReference? dossier = global::GalacticShrine.GalacticShrine.ObtenirLeDossier("Racine");

    Assert.NotNull(dossier);
    Assert.False(string.IsNullOrWhiteSpace(dossier.NomComplet));
  }

  [Fact(DisplayName = "Galactic Shrine | Obtenir Le Chemin | Retourne Un Chemin Pour Cle Texte")]
  public void GalacticShrine_ObtenirLeChemin_RetourneUnCheminPourCleTexte() {
    string? chemin = global::GalacticShrine.GalacticShrine.ObtenirLeChemin("Roaming");

    Assert.False(string.IsNullOrWhiteSpace(chemin));
  }

  [Fact(DisplayName = "Galactic Shrine | Obtenir Le Dossier Et Chemin | Retournent Null Pour Cle Absente")]
  public void GalacticShrine_ObtenirLeDossierEtChemin_RetournentNullPourCleAbsente() {
    Assert.Null(global::GalacticShrine.GalacticShrine.ObtenirLeDossier("CleAbsente"));
    Assert.Null(global::GalacticShrine.GalacticShrine.ObtenirLeChemin("CleAbsente"));
  }
}
