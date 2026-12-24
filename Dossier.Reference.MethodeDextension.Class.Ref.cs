/**
 * Copyright © 2023-2026, Galactic-Shrine - All Rights Reserved.
 * Copyright © 2023-2026, Galactic-Shrine - Tous droits réservés.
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
using GalacticShrine.Enumeration;

namespace GalacticShrine {

	/**
   * <summary>
   *   [FR] Méthodes d'extension pour passer des arguments DossierReference.
   *   [EN] Extension methods for passing DossierReference arguments.
   * </summary>
   **/
	public static class DossierReferenceMethodeDextension {

		/**
     * <summary>
     *   [FR] Désérialisation manuelle d'une référence de répertoire à partir d'un flux binaire.
     *   [EN] Manually deserialize a directory reference from a binary stream.
     * </summary>
     * <param name="Lecteur">
     *   [FR] Lecteur binaire à partir duquel lire.
     *   [EN] Binary reader to read from.
     * </param>
     * <returns>
     *   [FR] Nouvel objet DossierReference, ou null.
     *   [EN] New DossierReference object, or null.
     * </returns>
     **/
		public static DossierReference? ConsulterLeDossierReference(this BinaryReader Lecteur) {

			ArgumentNullException.ThrowIfNull(Lecteur);

			string NomComplet = Lecteur.ReadString();
			return (NomComplet.Length == 0) ? null : new DossierReference(NomComplet, Desinfecter.Aucun);
		}

		/**
     * <summary>
     *   [FR] Sérialise manuellement une référence de répertoire vers un flux binaire.
     *   [EN] Manually serialize a directory reference to a binary stream.
     * </summary>
     * <param name="Redacteur">
     *   [FR] Rédacteur binaire sur lequel écrire.
     *   [EN] Binary writer to write to.
     * </param>
     * <param name="Repertoire">
     *   [FR] La référence du répertoire à écrire.
     *   [EN] The directory reference to write.
     * </param>
     **/
		public static void Ecrire(this BinaryWriter Redacteur, DossierReference? Repertoire) {

			ArgumentNullException.ThrowIfNull(Redacteur);
			Redacteur.Write((Repertoire == null) ? string.Empty : Repertoire.NomComplet);
		}
	}
}
