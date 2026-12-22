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
using GalacticShrine.Tests.Shared;

namespace GalacticShrine.Tests.IO;

public sealed class FichierReferenceLectureTests {

  [Fact(DisplayName = "Fichier Reference | Lire Tout Le Texte Async | Lit Le Contenu")]
  public async Task FichierReference_LireToutLeTexteAsync_LitLeContenu() {
    using var temp = new RepertoireTemporaire("GsIoReadTextAsync");
    var fichier = new FichierReference(temp.Combiner("texte.txt"));
    await File.WriteAllTextAsync(fichier.NomComplet, "Bonjour async");

    string contenu = await fichier.LireToutLeTexteAsync(fichier);

    Assert.Equal("Bonjour async", contenu);
  }

  [Fact(DisplayName = "Fichier Reference | Lire Tout Le Texte Async | Avec Encodage Lit Le Contenu")]
  public async Task FichierReference_LireToutLeTexteAsync_AvecEncodage_LitLeContenu() {
    using var temp = new RepertoireTemporaire("GsIoReadTextAsyncEncoding");
    var fichier = new FichierReference(temp.Combiner("texte-utf8.txt"));
    await File.WriteAllTextAsync(fichier.NomComplet, "Étoile", Encoding.UTF8);

    string contenu = await fichier.LireToutLeTexteAsync(fichier, Encoding.UTF8);

    Assert.Equal("Étoile", contenu);
  }

  [Fact(DisplayName = "Fichier Systeme Reference | To String | Retourne Nom Complet")]
  public void FichierSystemeReference_ToString_RetourneNomComplet() {
    using var temp = new RepertoireTemporaire("GsIoToString");
    var fichier = new FichierReference(temp.Combiner("fichier.txt"));

    Assert.Equal(fichier.NomComplet, fichier.ToString());
  }

  [Fact(DisplayName = "Fichier Systeme Reference | Marque Par Rapport A | Avec Chemins Identiques Retourne Point")]
  public void FichierSystemeReference_MarqueParRapportA_AvecCheminsIdentiques_RetournePoint() {
    using var temp = new RepertoireTemporaire("GsIoRelativeSame");

    string relatif = temp.Dossier.MarqueParRapportA(temp.Dossier);

    Assert.Equal(".", relatif);
  }

  [Fact(DisplayName = "Dossier Reference | Equals Et Get Hash Code | Comparent Le Chemin Complet")]
  public void DossierReference_EqualsEtGetHashCode_ComparentLeCheminComplet() {
    using var temp = new RepertoireTemporaire("GsIoDirectoryEquals");
    var dossierA = new DossierReference(temp.Chemin);
    var dossierB = new DossierReference(Path.GetFullPath(temp.Chemin));

    Assert.True(dossierA == dossierB);
    Assert.False(dossierA != dossierB);
    Assert.Equal(dossierA, dossierB);
    Assert.Equal(dossierA.GetHashCode(), dossierB.GetHashCode());
  }
}
