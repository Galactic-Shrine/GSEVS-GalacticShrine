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
using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;

using GalacticShrine.Enumeration;
using GalacticShrine.Outils;

namespace GalacticShrine {

	/**
   * <summary>
   *   [FR] Méthodes d'extension pour la fonctionnalité FichierReference.
   *   [EN] Extension methods for FichierReference functionality.
   * </summary>
   **/
	public static class FichierReferenceMethodeDextension {

		/**
     * <summary>
     *   [FR] Sérialise manuellement une référence de fichier vers un flux binaire.
     *   [EN] Manually serializes a file reference to a binary stream.
     * </summary>
     * <param name="Redacteur">
     *   [FR] Rédacteur binaire sur lequel écrire.
     *   [EN] Binary writer to write to.
     * </param>
     * <param name="Fichier">
     *   [FR] La référence du fichier à écrire.
     *   [EN] The file reference to write.
     * </param>
     **/
		public static void Ecrire(this BinaryWriter Redacteur, FichierReference? Fichier) {

			ArgumentNullException.ThrowIfNull(Redacteur);
			Redacteur.Write((Fichier == null) ? string.Empty : Fichier.NomComplet);
		}

		/**
     * <summary>
     *   [FR] Sérialise manuellement une référence de fichier vers un flux binaire
     *        en utilisant une table d'identifiants uniques.
     *   [EN] Manually serializes a file reference to a binary stream
     *        using a lookup table of unique identifiers.
     * </summary>
     * <param name="Redacteur">
     *   [FR] Rédacteur binaire sur lequel écrire.
     *   [EN] Binary writer to write to.
     * </param>
     * <param name="Fichier">
     *   [FR] La référence du fichier à écrire.
     *   [EN] The file reference to write.
     * </param>
     * <param name="FichierAIdUnique">
     *   [FR] Table associant une référence de fichier à un identifiant unique.
     *   [EN] Table mapping a file reference to a unique identifier.
     * </param>
     **/
		public static void Ecrire(this BinaryWriter Redacteur, FichierReference? Fichier, Dictionary<FichierReference, int> FichierAIdUnique) {

			ArgumentNullException.ThrowIfNull(Redacteur);
			ArgumentNullException.ThrowIfNull(FichierAIdUnique);

			if(Fichier == null) {

				Redacteur.Write(-1);
			}
			else if(FichierAIdUnique.TryGetValue(Fichier, out int IdUnique)) {

				Redacteur.Write(IdUnique);
			}
			else {

				IdUnique = FichierAIdUnique.Count;
				FichierAIdUnique[Fichier] = IdUnique;
				Redacteur.Write(IdUnique);
				Redacteur.Ecrire(Fichier);
			}
		}

		/**
     * <summary>
     *   [FR] Désérialise manuellement une référence de fichier à partir d'un flux binaire.
     *   [EN] Manually deserializes a file reference from a binary stream.
     * </summary>
     * <param name="Lecteur">
     *   [FR] Lecteur binaire à partir duquel lire.
     *   [EN] Binary reader to read from.
     * </param>
     * <returns>
     *   [FR] Nouvel objet FichierReference ou null.
     *   [EN] New FichierReference object or null.
     * </returns>
     **/
		public static FichierReference? LireLaReferenceDuFichier(this BinaryReader Lecteur) {

			ArgumentNullException.ThrowIfNull(Lecteur);

			string NomComplet = Lecteur.ReadString();
			return (NomComplet.Length == 0) ? null : new FichierReference(NomComplet, Aseptise.Aucun);
		}

		/**
     * <summary>
     *   [FR] Désérialise une référence de fichier en utilisant une table de recherche
     *        pour éviter d'écrire le même nom plus d'une fois.
     *   [EN] Deserializes a file reference using a lookup table
     *        to avoid writing the same name more than once.
     * </summary>
     * <param name="Lecteur">
     *   [FR] La source à lire.
     *   [EN] The source to read from.
     * </param>
     * <param name="FichierUnique">
     *   [FR] Table des références de fichiers uniques.
     *   [EN] Table of unique file references.
     * </param>
     * <returns>
     *   [EN] File reference, or <c>null</c> for an absent reference.
     *   [FR] Référence de fichier, ou <c>null</c> si elle est absente.
     * </returns>
     **/
		public static FichierReference? LireLaReferenceDuFichier(this BinaryReader Lecteur, List<FichierReference?> FichierUnique) {

			ArgumentNullException.ThrowIfNull(Lecteur);
			ArgumentNullException.ThrowIfNull(FichierUnique);

			int IdUnique = Lecteur.ReadInt32();
			if(IdUnique == -1) {

				return null;
			}
			else if(IdUnique < FichierUnique.Count) {

				return FichierUnique[IdUnique];
			}
			else {

				FichierReference? Resultat = Lecteur.LireLaReferenceDuFichier();
				FichierUnique.Add(Resultat);
				return Resultat;
			}
		}

		/**
     * <summary>
     *   [FR] Obtient la taille du fichier sous forme lisible.  
     *   [EN] Gets the file size in a human-readable format.
     * </summary>
     **/
		public static string ObtenirLaTailleLisible(this FichierReference Fichier) => FormatteurDeTailleDeFichier.ObtenirLaTaille(Fichier);

		/**
     * <summary>
     *   [FR] Obtient de manière asynchrone la taille du fichier sous forme lisible.  
     *   [EN] Asynchronously gets the file size in a human-readable format.
     * </summary>
     **/
		public static Task<string> ObtenirLaTailleLisibleAsync(this FichierReference Fichier) => FormatteurDeTailleDeFichier.ObtenirLaTailleAsync(Fichier);
	}
}
