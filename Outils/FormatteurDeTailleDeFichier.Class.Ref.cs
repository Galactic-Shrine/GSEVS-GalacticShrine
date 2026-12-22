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
using System.Threading.Tasks;
using GalacticShrine.Exceptions;

namespace GalacticShrine.Outils {

	/**
   * <summary>
   *   [FR] Fournit des méthodes pour obtenir la taille des fichiers sous forme lisible.  
   *   [EN] Provides methods to get file sizes in a human-readable format.
   * </summary>
   **/
	public static class FormatteurDeTailleDeFichier {

		/**
		 * <summary>
		 *   [FR] Formate une taille en octets dans une chaîne lisible avec unités adaptées.  
		 *   [EN] Formats a size in bytes into a human-readable string with appropriate units.
		 * </summary>
		 * <param name="TailleEnOctets">
		 *   [FR] Taille en octets à formater.  
		 *   [EN] Size in bytes to format.
		 * </param>
		 * <returns>
		 *   [FR] Chaîne contenant la taille formatée.  
		 *   [EN] A string containing the formatted size.
		 * </returns>
		 **/
		private static string FormaterTaille(long TailleEnOctets) {

			string[] SuffixesDeTaille = ["octets", "Ko", "Mo", "Go", "To"];
			int Ordre = 0;
			double TailleFormatee = TailleEnOctets;

			while(TailleFormatee >= 1024 && Ordre < SuffixesDeTaille.Length - 1) {

				Ordre++;
				TailleFormatee /= 1024;
			}

			return $"{TailleFormatee:0.##} {SuffixesDeTaille[Ordre]}";
		}


		/**
     * <summary>
     *   [FR] Obtient la taille formatée d’un fichier à partir d’un chemin texte, 
     *        en s’appuyant en interne sur <see cref="FichierReference"/>.  
     *   [EN] Gets the formatted size of a file from a text path,
     *        internally using <see cref="FichierReference"/>.
     * </summary>
     * <param name="CheminDuFichier">
     *   [FR] Chemin du fichier à analyser.  
     *   [EN] Path of the file to analyze.
     * </param>
     * <returns>
     *   [FR] Chaîne contenant la taille formatée ou un message d’erreur.  
     *   [EN] A string containing the formatted size or an error message.
     * </returns>
     **/
		public static string ObtenirLaTaille(string CheminDuFichier) {

			if(string.IsNullOrWhiteSpace(CheminDuFichier)) {

				return "Le chemin d'accès est vide.";
			}

			try {

				// Vérification syntaxique de base du chemin (équivalent à ton code d'origine).
				if(CheminDuFichier.IndexOfAny(Path.GetInvalidPathChars()) >= 0) {

					return "Le chemin d'accès contient des caractères invalides.";
				}

				// Utilisation de FichierReference pour le reste de la logique.
				var Fichier = new FichierReference(CheminDuFichier);
				return ObtenirLaTaille(Fichier);
			}
			catch(GsCheminTropLongException) {

				return "Le chemin d'accès est trop long.";
			}
			catch(GsArgumentException) {

				// Couvre les cas de chemins invalides pour Path/GetFullPath/FichierReference.
				return "Le chemin d'accès contient des caractères invalides.";
			}
			catch(GsNonSupportesException) {

				return "Le chemin d'accès contient des caractères invalides.";
			}
			catch(GsException Exception) {

				return $"Erreur inconnue : {Exception.Message}";
			}
		}

		/**
     * <summary>
     *   [FR] Obtient la taille formatée d’un fichier à partir d’une <see cref="FichierReference"/>.  
     *   [EN] Gets the formatted size of a file from a <see cref="FichierReference"/>.
     * </summary>
     * <param name="Fichier">
     *   [FR] Référence du fichier dont on veut connaître la taille.  
     *   [EN] File reference whose size should be formatted.
     * </param>
     * <returns>
     *   [FR] Chaîne contenant la taille formatée ou un message d’erreur.  
     *   [EN] A string containing the formatted size or an error message.
     * </returns>
     **/
		public static string ObtenirLaTaille(FichierReference Fichier) {

			ArgumentNullException.ThrowIfNull(Fichier);

			try {

				// Vérification de l'existence du fichier via l’API FichierReference.
				if(!FichierReference.VerifieSiExiste(Fichier)) {

					return "Le fichier n'existe pas.";
				}

				// Récupération de la taille du fichier via FileInfo exposé par FichierReference.
				long TailleEnOctets = Fichier.InformationsDuFichier().Length;

				return FormaterTaille(TailleEnOctets);
			}
			catch(GsAccesNonAutoriseException) {

				return "Accès refusé au fichier.";
			}
			catch(GsCheminTropLongException) {

				return "Le chemin d'accès est trop long.";
			}
			catch(GsException Exception) {

				return $"Erreur inconnue : {Exception.Message}";
			}
		}

		/**
     * <summary>
     *   [FR] Obtient de manière asynchrone la taille formatée d’un fichier à partir d’un chemin texte, 
     *        en s’appuyant en interne sur <see cref="FichierReference"/>.  
     *   [EN] Asynchronously gets the formatted size of a file from a text path,
     *        internally using <see cref="FichierReference"/>.
     * </summary>
     * <param name="CheminDuFichier">
     *   [FR] Chemin du fichier à analyser.  
     *   [EN] Path of the file to analyze.
     * </param>
     * <returns>
     *   [FR] Tâche retournant une chaîne contenant la taille formatée ou un message d’erreur.  
     *   [EN] A task returning a string containing the formatted size or an error message.
     * </returns>
     **/
		public static async Task<string> ObtenirLaTailleAsync(string CheminDuFichier) {

			if(string.IsNullOrWhiteSpace(CheminDuFichier)) {

				return "Le chemin d'accès est vide.";
			}

			try {

				if(CheminDuFichier.IndexOfAny(Path.GetInvalidPathChars()) >= 0) {

					return "Le chemin d'accès contient des caractères invalides.";
				}

				var Fichier = new FichierReference(CheminDuFichier);
				return await ObtenirLaTailleAsync(Fichier).ConfigureAwait(false);
			}
			catch(GsCheminTropLongException) {

				return "Le chemin d'accès est trop long.";
			}
			catch(GsArgumentException) {

				return "Le chemin d'accès contient des caractères invalides.";
			}
			catch(GsNonSupportesException) {

				return "Le chemin d'accès contient des caractères invalides.";
			}
			catch(GsException Exception) {

				return $"Erreur inconnue : {Exception.Message}";
			}
		}

		/**
     * <summary>
     *   [FR] Obtient de manière asynchrone la taille formatée d’un fichier à partir d’une <see cref="FichierReference"/>.  
     *   [EN] Asynchronously gets the formatted size of a file from a <see cref="FichierReference"/>.
     * </summary>
     * <param name="Fichier">
     *   [FR] Référence du fichier dont on veut connaître la taille.  
     *   [EN] File reference whose size should be formatted.
     * </param>
     * <returns>
     *   [FR] Tâche retournant une chaîne contenant la taille formatée ou un message d’erreur.  
     *   [EN] A task returning a string containing the formatted size or an error message.
     * </returns>
     **/
		public static async Task<string> ObtenirLaTailleAsync(FichierReference Fichier) {

			ArgumentNullException.ThrowIfNull(Fichier);

			try {

				if(!FichierReference.VerifieSiExiste(Fichier)) {

					return "Le fichier n'existe pas.";
				}

				// On encapsule la lecture de FileInfo dans un Task.Run pour respecter le modèle async.
				long TailleEnOctets = await Task.Run(() => Fichier.InformationsDuFichier().Length).ConfigureAwait(false);

				return FormaterTaille(TailleEnOctets);

			}
			catch(GsAccesNonAutoriseException) {

				return "Accès refusé au fichier.";
			}
			catch(GsCheminTropLongException) {

				return "Le chemin d'accès est trop long.";
			}
			catch(GsException Exception) {

				return $"Erreur inconnue : {Exception.Message}";
			}
		}
	}
}
