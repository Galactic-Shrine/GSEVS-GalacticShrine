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
using GalacticShrine;

namespace GalacticShrine.Tests.Shared;

/**
 * <summary>
 *   [FR] Fournit un dossier temporaire automatiquement supprimé à la fin du test.
 *   [EN] Provides a temporary directory automatically deleted at the end of the test.
 * </summary>
 **/
public sealed class RepertoireTemporaire : IDisposable {

	public string Chemin { get; }

	public DossierReference Dossier => new(Chemin);

	public RepertoireTemporaire(string Prefixe = "GalacticShrineTests") {

		Chemin = Path.Combine(Path.GetTempPath(), $"{Prefixe}_{Guid.NewGuid():N}");
		Directory.CreateDirectory(Chemin);
	}

	public string Combiner(params string[] Fragments) {

		var Elements = new string[Fragments.Length + 1];
		Elements[0] = Chemin;
		Array.Copy(Fragments, 0, Elements, 1, Fragments.Length);

		return Path.Combine(Elements);
	}

	public void Dispose() {

		try {

			if(Directory.Exists(Chemin)) {

				Directory.Delete(Chemin, recursive: true);
			}
		}
		catch(IOException) {

			// [FR] Un test ne doit pas masquer son résultat principal à cause d'un nettoyage tardif.
			// [EN] A test should not hide its main result because of delayed cleanup.
		}
		catch(UnauthorizedAccessException) {

			// [FR] Même logique que pour IOException.
			// [EN] Same behavior as IOException.
		}
	}
}
