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

using System.Text;
using GalacticShrine;
using GalacticShrine.IO;
using GalacticShrine.Tests.Shared;

namespace GalacticShrine.Tests.IO;

public sealed class ReferenceSystemeFichierComplementsTests {

  [Fact(DisplayName = "Dossier Reference | Est Le Repertoire Racine | Retourne True Pour Racine")]
  public void DossierReference_EstLeRepertoireRacine_RetourneTruePourRacine() {
    string racine = Path.GetPathRoot(Path.GetTempPath())!;
    var dossier = new DossierReference(racine);

    Assert.True(dossier.EstLeRepertoireRacine());
  }

  [Fact(DisplayName = "Dossier Reference | Repertoire Parrent | Retourne Null Pour Racine")]
  public void DossierReference_RepertoireParrent_RetourneNullPourRacine() {
    string racine = Path.GetPathRoot(Path.GetTempPath())!;
    var dossier = new DossierReference(racine);

    Assert.Null(dossier.RepertoireParrent);
  }

  [Fact(DisplayName = "Dossier Reference | Obtenir Le Dossier Special | Retourne Null Ou Dossier Valide")]
  public void DossierReference_ObtenirLeDossierSpecial_RetourneNullOuDossierValide() {
    DossierReference? dossier = DossierReference.ObtenirLeDossierSpecial(Environment.SpecialFolder.UserProfile);

    if(dossier is not null) {
      Assert.False(string.IsNullOrWhiteSpace(dossier.NomComplet));
      Assert.Equal(Path.GetFullPath(dossier.NomComplet).TrimEnd(Path.DirectorySeparatorChar), dossier.NomComplet.TrimEnd(Path.DirectorySeparatorChar));
    }
  }

  [Fact(DisplayName = "Dossier Reference | Constructeur Directory Info | Utilise Le Chemin Complet")]
  public void DossierReference_ConstructeurDirectoryInfo_UtiliseLeCheminComplet() {
    using var temp = new RepertoireTemporaire("GsIoDirectoryInfo");
    var info = new DirectoryInfo(temp.Chemin);

    var dossier = new DossierReference(info);

    Assert.Equal(Path.GetFullPath(temp.Chemin), dossier.NomComplet);
  }

  [Fact(DisplayName = "Fichier Reference | Constructeur File Info | Utilise Le Chemin Complet")]
  public void FichierReference_ConstructeurFileInfo_UtiliseLeCheminComplet() {
    using var temp = new RepertoireTemporaire("GsIoFileInfo");
    string chemin = temp.Combiner("fichier.txt");
    File.WriteAllText(chemin, "contenu");
    var info = new FileInfo(chemin);

    var fichier = new FichierReference(info);

    Assert.Equal(info.FullName, fichier.NomComplet);
  }

  [Fact(DisplayName = "Fichier Reference | Informations Du Fichier | Retourne File Info Du Chemin")]
  public void FichierReference_InformationsDuFichier_RetourneFileInfoDuChemin() {
    using var temp = new RepertoireTemporaire("GsIoFileInfoMethod");
    var fichier = new FichierReference(temp.Combiner("info.txt"));

    FileInfo info = fichier.InformationsDuFichier();

    Assert.Equal(fichier.NomComplet, info.FullName);
  }

  [Fact(DisplayName = "Fichier Reference | Operateur Plus | Ajoute Le Suffixe")]
  public void FichierReference_OperateurPlus_AjouteLeSuffixe() {
    using var temp = new RepertoireTemporaire("GsIoOperatorPlus");
    var fichier = new FichierReference(temp.Combiner("archive"));

    FichierReference resultat = fichier + ".bak";

    Assert.Equal(fichier.NomComplet + ".bak", resultat.NomComplet);
  }

  [Fact(DisplayName = "Fichier Reference | Definir Et Obtenir Derniere Heure Decriture | Fonctionne")]
  public void FichierReference_DefinirEtObtenirDerniereHeureDecriture_Fonctionne() {
    using var temp = new RepertoireTemporaire("GsIoDateLocale");
    var fichier = new FichierReference(temp.Combiner("date.txt"));
    File.WriteAllText(fichier.NomComplet, "contenu");
    DateTime dateAttendue = new DateTime(2024, 2, 3, 4, 5, 6, DateTimeKind.Local);

    FichierReference.DefinirLaDerniereHeureDecriture(fichier, dateAttendue);

    DateTime dateObtenue = FichierReference.ObtenirLaDerniereHeureDecriture(fichier);
    Assert.True(Math.Abs((dateObtenue - dateAttendue).TotalSeconds) < 2);
  }

  [Fact(DisplayName = "Fichier Reference | Rendre Inscriptibles | Retire Attribut Read Only")]
  public void FichierReference_RendreInscriptibles_RetireAttributReadOnly() {
    using var temp = new RepertoireTemporaire("GsIoWritable");
    var fichier = new FichierReference(temp.Combiner("readonly.txt"));
    File.WriteAllText(fichier.NomComplet, "contenu");
    File.SetAttributes(fichier.NomComplet, File.GetAttributes(fichier.NomComplet) | FileAttributes.ReadOnly);

    FichierReference.RendreInscriptibles(fichier);

    Assert.False((File.GetAttributes(fichier.NomComplet) & FileAttributes.ReadOnly) == FileAttributes.ReadOnly);
  }

  [Fact(DisplayName = "Fichier Reference | Rendre Inscriptibles Async | Retire Attribut Read Only")]
  public async Task FichierReference_RendreInscriptiblesAsync_RetireAttributReadOnly() {
    using var temp = new RepertoireTemporaire("GsIoWritableAsync");
    var fichier = new FichierReference(temp.Combiner("readonly-async.txt"));
    File.WriteAllText(fichier.NomComplet, "contenu");
    File.SetAttributes(fichier.NomComplet, File.GetAttributes(fichier.NomComplet) | FileAttributes.ReadOnly);

    await FichierReference.RendreInscriptiblesAsync(fichier);

    Assert.False((File.GetAttributes(fichier.NomComplet) & FileAttributes.ReadOnly) == FileAttributes.ReadOnly);
  }

  [Fact(DisplayName = "Fichier Reference | Ajouter Ligne Async | Ajoute Le Contenu")]
  public async Task FichierReference_AjouterLigneAsync_AjouteLeContenu() {
    using var temp = new RepertoireTemporaire("GsIoAppendAsync");
    var fichier = new FichierReference(temp.Combiner("append.txt"));
    await FichierReference.EcrireToutesLeslignesAsync(fichier, new[] { "Alpha" }, Encoding.UTF8);

    await FichierReference.AjouterLigneAsync(fichier, "Beta", Encoding.UTF8);

    string contenu = await File.ReadAllTextAsync(fichier.NomComplet, Encoding.UTF8);
    Assert.Contains("Alpha", contenu);
    Assert.Contains("Beta", contenu);
  }

  [Fact(DisplayName = "Fichier Systeme Reference | Contient Tous Les Noms | Retourne True Quand Tous Les Segments Sont Presents")]
  public void FichierSystemeReference_ContientTousLesNoms_RetourneTrueQuandTousLesSegmentsSontPresents() {
    using var temp = new RepertoireTemporaire("GsIoTousNoms");
    var fichier = FichierReference.Combiner(temp.Dossier, "Cache", "Intermediaire", "fichier.txt");

    Assert.True(fichier.ContientTousLesNoms(new[] { "Cache", "Intermediaire" }, temp.Dossier));
  }

  [Fact(DisplayName = "Fichier Systeme Reference | Contient Tous Les Noms | Retourne False Quand Un Segment Manque")]
  public void FichierSystemeReference_ContientTousLesNoms_RetourneFalseQuandUnSegmentManque() {
    using var temp = new RepertoireTemporaire("GsIoTousNomsAbsent");
    var fichier = FichierReference.Combiner(temp.Dossier, "Cache", "fichier.txt");

    Assert.False(fichier.ContientTousLesNoms(new[] { "Cache", "Intermediaire" }, temp.Dossier));
  }

  [Fact(DisplayName = "Chemin | Obtenir Le Nom De Fichier | Retourne Le Nom")]
  public void Chemin_ObtenirLeNomDeFichier_RetourneLeNom() {
    string chemin = Path.Combine("A", "B", "fichier.txt");

    Assert.Equal("fichier.txt", Chemin.ObtenirLeNomDeFichier(chemin));
    Assert.Equal("fichier.txt", Chemin.ObtenirLeNomDeFichier(chemin.AsSpan()).ToString());
  }

  [Fact(DisplayName = "Chemin | Combiner | Avec Deux Trois Quatre Segments Et Params Utilise Path Combine")]
  public void Chemin_Combiner_AvecDeuxTroisQuatreSegmentsEtParams_UtilisePathCombine() {
    Assert.Equal(Path.Combine("A", "B"), Chemin.Combiner("A", "B"));
    Assert.Equal(Path.Combine("A", "B", "C"), Chemin.Combiner("A", "B", "C"));
    Assert.Equal(Path.Combine("A", "B", "C", "D"), Chemin.Combiner("A", "B", "C", "D"));
    Assert.Equal(Path.Combine("A", "B", "C", "D", "E"), Chemin.Combiner("A", "B", "C", "D", "E"));
  }
}
