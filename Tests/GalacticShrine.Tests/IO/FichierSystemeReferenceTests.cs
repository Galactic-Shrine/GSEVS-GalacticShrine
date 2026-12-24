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
using GalacticShrine.Tests.Shared;

namespace GalacticShrine.Tests.IO;

public sealed class FichierSystemeReferenceTests {

  [Fact(DisplayName = "Fichier Reference | Equals Et Get Hash Code | Comparent Le Chemin Complet")]
  public void FichierReference_EqualsEtGetHashCode_ComparentLeCheminComplet() {
    using var temp = new RepertoireTemporaire("GsIoEquals");
    string chemin = temp.Combiner("test.txt");

    var referenceA = new FichierReference(chemin);
    var referenceB = new FichierReference(Path.GetFullPath(chemin));

    Assert.True(referenceA == referenceB);
    Assert.False(referenceA != referenceB);
    Assert.Equal(referenceA, referenceB);
    Assert.Equal(referenceA.GetHashCode(), referenceB.GetHashCode());
  }

  [Fact(DisplayName = "Fichier Reference | Marquer A Distance | Ne Normalise Pas Le Chemin")]
  public void FichierReference_MarquerADistance_NeNormalisePasLeChemin() {
    const string cheminDistant = "/serveur/projet/fichier.txt";

    var reference = FichierReference.MarquerADistance(cheminDistant);

    Assert.Equal(cheminDistant, reference.NomComplet);
  }

  [Fact(DisplayName = "Fichier Reference | Obtenir Et Definir Des Attributs | Fonctionne")]
  public void FichierReference_ObtenirEtDefinirDesAttributs_Fonctionne() {
    using var temp = new RepertoireTemporaire("GsIoAttributs");
    var fichier = new FichierReference(temp.Combiner("attributs.txt"));
    File.WriteAllText(fichier.NomComplet, "contenu");

    FileAttributes anciensAttributs = File.GetAttributes(fichier.NomComplet);

    try {
      FichierReference.DefinirDesAttributs(fichier, anciensAttributs | FileAttributes.ReadOnly);

      FileAttributes attributs = FichierReference.ObtenirDesAttributs(fichier);
      Assert.True((attributs & FileAttributes.ReadOnly) == FileAttributes.ReadOnly);
    }
    finally {
      File.SetAttributes(fichier.NomComplet, anciensAttributs);
    }
  }

  [Fact(DisplayName = "Fichier Reference | Obtenir Et Definir Des Attributs Async | Fonctionne")]
  public async Task FichierReference_ObtenirEtDefinirDesAttributsAsync_Fonctionne() {
    using var temp = new RepertoireTemporaire("GsIoAttributsAsync");
    var fichier = new FichierReference(temp.Combiner("attributs-async.txt"));
    File.WriteAllText(fichier.NomComplet, "contenu");

    FileAttributes anciensAttributs = File.GetAttributes(fichier.NomComplet);

    try {
      await FichierReference.DefinirDesAttributsAsync(fichier, anciensAttributs | FileAttributes.ReadOnly);

      FileAttributes attributs = await FichierReference.ObtenirDesAttributsAsync(fichier);
      Assert.True((attributs & FileAttributes.ReadOnly) == FileAttributes.ReadOnly);
    }
    finally {
      File.SetAttributes(fichier.NomComplet, anciensAttributs);
    }
  }

  [Fact(DisplayName = "Fichier Reference | Obtenir Et Definir Derniere Heure Decriture Utc | Fonctionne")]
  public void FichierReference_ObtenirEtDefinirDerniereHeureDecritureUtc_Fonctionne() {
    using var temp = new RepertoireTemporaire("GsIoDateUtc");
    var fichier = new FichierReference(temp.Combiner("date.txt"));
    File.WriteAllText(fichier.NomComplet, "contenu");

    DateTime dateAttendue = new DateTime(2024, 1, 2, 3, 4, 5, DateTimeKind.Utc);

    FichierReference.DefinirLaDerniereHeureDecritureUtc(fichier, dateAttendue);

    DateTime dateObtenue = FichierReference.ObtenirLaDerniereHeureDecritureUtc(fichier);
    Assert.True(Math.Abs((dateObtenue - dateAttendue).TotalSeconds) < 2);
  }

  [Fact(DisplayName = "Fichier Reference | Ouvrir | Permet De Lire Le Contenu")]
  public void FichierReference_Ouvrir_PermetDeLireLeContenu() {
    using var temp = new RepertoireTemporaire("GsIoOuvrir");
    var fichier = new FichierReference(temp.Combiner("lecture.txt"));
    File.WriteAllText(fichier.NomComplet, "Lecture");

    using FileStream flux = FichierReference.Ouvrir(fichier, FileMode.Open, FileAccess.Read, FileShare.Read);
    using var lecteur = new StreamReader(flux, Encoding.UTF8);

    Assert.Equal("Lecture", lecteur.ReadToEnd());
  }

  [Fact(DisplayName = "Fichier Reference | Lire Et Ecrire Octets Async | Fonctionne")]
  public async Task FichierReference_LireEtEcrireOctetsAsync_Fonctionne() {
    using var temp = new RepertoireTemporaire("GsIoOctetsAsync");
    var fichier = new FichierReference(temp.Combiner("data.bin"));
    byte[] contenu = [10, 20, 30, 40];

    await FichierReference.EcrireTousLesOctetsAsync(fichier, contenu);
    byte[] resultat = await fichier.LireTousLesOctetsAsync(fichier);

    Assert.Equal(contenu, resultat);
  }

  [Fact(DisplayName = "Fichier Reference | Lire Et Ecrire Lignes Async Avec Encodage | Fonctionne")]
  public async Task FichierReference_LireEtEcrireLignesAsyncAvecEncodage_Fonctionne() {
    using var temp = new RepertoireTemporaire("GsIoLignesAsync");
    var fichier = new FichierReference(temp.Combiner("lignes.txt"));
    string[] lignes = ["Alpha", "Bêta"];

    await FichierReference.EcrireToutesLeslignesAsync(fichier, lignes, Encoding.UTF8);
    string[] resultat = await fichier.LireToutLesLignesAsync(fichier, Encoding.UTF8);

    Assert.Equal(lignes, resultat);
  }

  [Fact(DisplayName = "Dossier Reference | Repertoire Parent Et Depuis Le Fichier | Retournent Le Dossier Parent")]
  public void DossierReference_RepertoireParentEtDepuisLeFichier_RetournentLeDossierParent() {
    using var temp = new RepertoireTemporaire("GsIoParent");
    string sousDossier = temp.Combiner("Sous");
    Directory.CreateDirectory(sousDossier);
    var fichier = new FichierReference(Path.Combine(sousDossier, "fichier.txt"));

    DossierReference parent = DossierReference.ObtenirLeRepertoireParrent(fichier);
    DossierReference? depuisLeFichier = DossierReference.DepuisLeFichier(fichier);

    Assert.Equal(Path.GetFullPath(sousDossier), parent.NomComplet);
    Assert.Equal(parent, depuisLeFichier);
  }

  [Fact(DisplayName = "Dossier Reference | Fichiers Enumerer | Retourne Les Fichiers Du Dossier")]
  public void DossierReference_FichiersEnumerer_RetourneLesFichiersDuDossier() {
    using var temp = new RepertoireTemporaire("GsIoEnumFichiers");
    File.WriteAllText(temp.Combiner("a.txt"), "A");
    File.WriteAllText(temp.Combiner("b.log"), "B");

    var fichiers = DossierReference.FichiersEnumerer(temp.Dossier, "*.txt").ToList();

    Assert.Single(fichiers);
    Assert.Equal("a.txt", fichiers[0].ObtenirLeNomDeFichier());
  }

  [Fact(DisplayName = "Dossier Reference | Repertoire Enumerer | Retourne Les Sous Dossiers")]
  public void DossierReference_RepertoireEnumerer_RetourneLesSousDossiers() {
    using var temp = new RepertoireTemporaire("GsIoEnumDossiers");
    Directory.CreateDirectory(temp.Combiner("A"));
    Directory.CreateDirectory(temp.Combiner("B"));

    var dossiers = DossierReference.RepertoireEnumerer(temp.Dossier).Select(d => d.ObtenirLeNomDuRepertoire()).ToArray();

    Assert.Contains("A", dossiers);
    Assert.Contains("B", dossiers);
  }

  [Fact(DisplayName = "Dossier Reference | Definir Le Repertoire Actuel | Modifie Puis Restaure Le Repertoire Courant")]
  public void DossierReference_DefinirLeRepertoireActuel_ModifiePuisRestaureLeRepertoireCourant() {
    string ancienRepertoire = Directory.GetCurrentDirectory();
    using var temp = new RepertoireTemporaire("GsIoCurrentDirectory");

    try {
      DossierReference.DefinirLeRepertoireActuel(temp.Dossier);

      Assert.Equal(temp.Dossier, DossierReference.ObtenirLeRepertoireActuel());
    }
    finally {
      Directory.SetCurrentDirectory(ancienRepertoire);
    }
  }

  [Fact(DisplayName = "Fichier Systeme Reference | Possede Lextension | Accepte Avec Ou Sans Point")]
  public void FichierSystemeReference_PossedeLextension_AccepteAvecOuSansPoint() {
    using var temp = new RepertoireTemporaire("GsIoExtension");
    var fichier = new FichierReference(temp.Combiner("archive.tar.gz"));

    Assert.True(fichier.PossedeLextension("gz"));
    Assert.True(fichier.PossedeLextension(".gz"));
    Assert.False(fichier.PossedeLextension("tar"));
  }

  [Fact(DisplayName = "Fichier Systeme Reference | Est Sous Le Repertoire | Detecte Le Sous Chemin")]
  public void FichierSystemeReference_EstSousLeRepertoire_DetecteLeSousChemin() {
    using var temp = new RepertoireTemporaire("GsIoSousDossier");
    var fichier = FichierReference.Combiner(temp.Dossier, "Sous", "fichier.txt");
    var autreDossier = new DossierReference(Path.Combine(Path.GetTempPath(), "GsIoAutre_" + Guid.NewGuid().ToString("N")));

    Assert.True(fichier.EstSousLeRepertoire(temp.Dossier));
    Assert.False(fichier.EstSousLeRepertoire(autreDossier));
  }

  [Fact(DisplayName = "Fichier Systeme Reference | Contient Le Nom | Detecte Un Segment Complet")]
  public void FichierSystemeReference_ContientLeNom_DetecteUnSegmentComplet() {
    using var temp = new RepertoireTemporaire("GsIoNom");
    var fichier = FichierReference.Combiner(temp.Dossier, "Cache", "fichier.txt");

    Assert.True(fichier.ContientLeNom("Cache", temp.Dossier));
    Assert.False(fichier.ContientLeNom("Cac", temp.Dossier));
  }

  [Fact(DisplayName = "Fichier Systeme Reference | Marque Par Rapport A | Retourne Un Chemin Relatif")]
  public void FichierSystemeReference_MarqueParRapportA_RetourneUnCheminRelatif() {
    using var temp = new RepertoireTemporaire("GsIoRelatif");
    var fichier = FichierReference.Combiner(temp.Dossier, "Sous", "fichier.txt");

    string relatif = fichier.MarqueParRapportA(temp.Dossier);

    Assert.Equal(Path.Combine("Sous", "fichier.txt"), relatif);
  }

  [Fact(DisplayName = "Fichier Systeme Reference | Fichier Reference Methode Dextension | Ecrit Et Lit Une Reference Binaire")]
  public void FichierReferenceMethodeDextension_EcritEtLitUneReferenceBinaire() {
    using var temp = new RepertoireTemporaire("GsIoBinaryFile");
    var fichier = new FichierReference(temp.Combiner("binaire.txt"));
    using var memoire = new MemoryStream();

    using(var redacteur = new BinaryWriter(memoire, Encoding.UTF8, leaveOpen: true)) {
      redacteur.Ecrire(fichier);
    }

    memoire.Position = 0;
    using var lecteur = new BinaryReader(memoire, Encoding.UTF8, leaveOpen: true);
    FichierReference? resultat = lecteur.LireLaReferenceDuFichier();

    Assert.Equal(fichier, resultat);
  }

  [Fact(DisplayName = "Fichier Systeme Reference | Dossier Reference Methode Dextension | Ecrit Et Lit Une Reference Binaire")]
  public void DossierReferenceMethodeDextension_EcritEtLitUneReferenceBinaire() {
    using var temp = new RepertoireTemporaire("GsIoBinaryDirectory");
    using var memoire = new MemoryStream();

    using(var redacteur = new BinaryWriter(memoire, Encoding.UTF8, leaveOpen: true)) {
      redacteur.Ecrire(temp.Dossier);
    }

    memoire.Position = 0;
    using var lecteur = new BinaryReader(memoire, Encoding.UTF8, leaveOpen: true);
    DossierReference? resultat = lecteur.ConsulterLeDossierReference();

    Assert.Equal(temp.Dossier, resultat);
  }
}
