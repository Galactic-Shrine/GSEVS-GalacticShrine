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
using GalacticShrine.IO;

namespace GalacticShrine.Tests.IO;

public sealed class FichierReferenceTests {

  private static string CreerDossierTemporaire() {
    string dossier = Path.Combine(Path.GetTempPath(), "GsIoTests_" + Guid.NewGuid().ToString("N"));
    Directory.CreateDirectory(dossier);
    return dossier;
  }

  [Fact(DisplayName = "Fichier Reference | Constructeur | Normalise Le Chemin Complet")]
  public void FichierReference_Constructeur_NormaliseLeCheminComplet() {
    string chemin = Path.Combine(CreerDossierTemporaire(), "test.txt");
    var reference = new FichierReference(chemin);
    Assert.Equal(Path.GetFullPath(chemin), reference.NomComplet);
  }

  [Fact(DisplayName = "Fichier Reference | Constructeur | Avec Chemin Termine Par Separateur Leve Argument Exception")]
  public void FichierReference_Constructeur_AvecCheminTermineParSeparateur_LeveArgumentException() {
    string dossier = CreerDossierTemporaire() + Path.DirectorySeparatorChar;
    Assert.Throws<ArgumentException>(() => new FichierReference(dossier));
  }

  [Fact(DisplayName = "Fichier Reference | Noms Et Extensions | Retournent Les Valeurs Attendues")]
  public void NomsEtExtensions_RetournentLesValeursAttendues() {
    var reference = new FichierReference(Path.Combine(CreerDossierTemporaire(), "archive.tar.gz"));
    Assert.Equal("archive.tar.gz", reference.ObtenirLeNomDeFichier());
    Assert.Equal("archive.tar", reference.ObtenirLeNomDeFichierSansExtension());
    Assert.Equal("archive", reference.ObtenirLeNomDeFichierSansAucuneExtension());
    Assert.Equal(".gz", reference.ObtenirLextension());
  }

  [Fact(DisplayName = "Fichier Reference | Modifier Lextension | Retourne Une Nouvelle Reference Avec La Nouvelle Extension")]
  public void ModifierLextension_RetourneUneNouvelleReferenceAvecLaNouvelleExtension() {
    var reference = new FichierReference(Path.Combine(CreerDossierTemporaire(), "test.txt"));
    var modifie = reference.ModifierLextension(".json");
    Assert.EndsWith(".json", modifie.NomComplet, StringComparison.OrdinalIgnoreCase);
  }

  [Fact(DisplayName = "Fichier Reference | Combiner | Cree Une Reference Fichier Sous Le Dossier")]
  public void Combiner_CreeUneReferenceFichierSousLeDossier() {
    var dossier = new DossierReference(CreerDossierTemporaire());
    var fichier = FichierReference.Combiner(dossier, "Sous", "test.txt");
    Assert.Contains("Sous", fichier.NomComplet);
    Assert.EndsWith("test.txt", fichier.NomComplet, StringComparison.OrdinalIgnoreCase);
  }

  [Fact(DisplayName = "Fichier Reference | Lire Et Ecrire Texte | Fonctionne Avec Encodage")]
  public void LireEtEcrireTexte_FonctionneAvecEncodage() {
    string dossier = CreerDossierTemporaire();
    try {
      var fichier = new FichierReference(Path.Combine(dossier, "test.txt"));
      FichierReference.EcrireToutLeTexte(fichier, "Bonjour", Encoding.UTF8);
      Assert.Equal("Bonjour", FichierReference.LireToutLeTexte(fichier, Encoding.UTF8));
    }
    finally { Directory.Delete(dossier, true); }
  }

  [Fact(DisplayName = "Fichier Reference | Lire Et Ecrire Texte Async | Fonctionne")]
  public async Task LireEtEcrireTexteAsync_Fonctionne() {
    string dossier = CreerDossierTemporaire();
    try {
      var fichier = new FichierReference(Path.Combine(dossier, "async.txt"));
      await FichierReference.EcrireToutLeTexteAsync(fichier, "Async");
      Assert.Equal("Async", await File.ReadAllTextAsync(fichier.NomComplet));
    }
    finally { Directory.Delete(dossier, true); }
  }

  [Fact(DisplayName = "Fichier Reference | Lire Et Ecrire Octets | Fonctionne")]
  public void LireEtEcrireOctets_Fonctionne() {
    string dossier = CreerDossierTemporaire();
    try {
      var fichier = new FichierReference(Path.Combine(dossier, "data.bin"));
      byte[] contenu = [1, 2, 3, 4];
      FichierReference.EcrireTousLesOctets(fichier, contenu);
      Assert.Equal(contenu, FichierReference.LireTousLesOctets(fichier));
    }
    finally { Directory.Delete(dossier, true); }
  }

  [Fact(DisplayName = "Ecrire Toutes Leslignes | Et Lire Tout Les Lignes | Fonctionne")]
  public void EcrireToutesLeslignes_EtLireToutLesLignes_Fonctionne() {
    string dossier = CreerDossierTemporaire();
    try {
      var fichier = new FichierReference(Path.Combine(dossier, "lignes.txt"));
      FichierReference.EcrireToutesLeslignes(fichier, new[] { "A", "B" });
      Assert.Equal(new[] { "A", "B" }, FichierReference.LireToutLesLignes(fichier));
    }
    finally { Directory.Delete(dossier, true); }
  }

  [Fact(DisplayName = "Fichier Reference | Ajouter Ligne | Ajoute Une Ligne Au Fichier Existant")]
  public void AjouterLigne_AjouteUneLigneAuFichierExistant() {
    string dossier = CreerDossierTemporaire();
    try {
      var fichier = new FichierReference(Path.Combine(dossier, "append.txt"));
      FichierReference.EcrireToutesLeslignes(fichier, new[] { "A" });
      FichierReference.AjouterLigne(fichier, "B");
      string contenu = FichierReference.LireToutLeTexte(fichier);
      Assert.Contains("A", contenu);
      Assert.Contains("B", contenu);
    }
    finally { Directory.Delete(dossier, true); }
  }

  [Fact(DisplayName = "Fichier Reference | Verifie Si Existe | Retourne True Seulement Si Le Fichier Existe")]
  public void VerifieSiExiste_RetourneTrueSeulementSiLeFichierExiste() {
    string dossier = CreerDossierTemporaire();
    try {
      var fichier = new FichierReference(Path.Combine(dossier, "exist.txt"));
      Assert.False(FichierReference.VerifieSiExiste(fichier));
      File.WriteAllText(fichier.NomComplet, "ok");
      Assert.True(FichierReference.VerifieSiExiste(fichier));
    }
    finally { Directory.Delete(dossier, true); }
  }

  [Fact(DisplayName = "Fichier Reference | Copier Deplacer Supprimer | Fonctionnent")]
  public void CopierDeplacerSupprimer_Fonctionnent() {
    string dossier = CreerDossierTemporaire();
    try {
      var source = new FichierReference(Path.Combine(dossier, "source.txt"));
      var copie = new FichierReference(Path.Combine(dossier, "copie.txt"));
      var destination = new FichierReference(Path.Combine(dossier, "destination.txt"));
      FichierReference.EcrireToutLeTexte(source, "contenu");
      FichierReference.Copier(source, copie);
      Assert.True(FichierReference.VerifieSiExiste(copie));
      FichierReference.Deplacer(copie, destination);
      Assert.False(FichierReference.VerifieSiExiste(copie));
      Assert.True(FichierReference.VerifieSiExiste(destination));
      FichierReference.Supprimer(destination);
      Assert.False(FichierReference.VerifieSiExiste(destination));
    }
    finally { Directory.Delete(dossier, true); }
  }

  [Fact(DisplayName = "Dossier Reference | Creer Verifier Supprimer | Fonctionne")]
  public void DossierReference_CreerVerifierSupprimer_Fonctionne() {
    string dossier = Path.Combine(Path.GetTempPath(), "GsDossierTests_" + Guid.NewGuid().ToString("N"));
    var reference = new DossierReference(dossier);
    DossierReference.Creer(reference);
    Assert.True(DossierReference.VerifieSiExiste(reference));
    DossierReference.Supprimer(reference, true);
    Assert.False(DossierReference.VerifieSiExiste(reference));
  }

  [Fact(DisplayName = "Chemin | Combiner | Utilise Path Combine")]
  public void Chemin_Combiner_UtilisePathCombine() {
    Assert.Equal(Path.Combine("A", "B", "C"), Chemin.Combiner("A", "B", "C"));
  }
}
