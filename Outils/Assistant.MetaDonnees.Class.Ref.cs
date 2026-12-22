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
using System.Collections.Generic;
using System.Globalization;
using System.Text;
using System.Text.Json;

namespace GalacticShrine.Outils {

	/**
	 * <summary>
	 *   [FR] Utilitaires pour construire / parser la métadonnée globale.  
	 *   [EN] Helpers to build / parse global metadata.
	 * </summary>
	 * <remarks>
	 *   [FR]
	 *   - Format de stockage brut : <c>"Cle1=Valeur1;Cle2=Valeur2;..."</c>  
	 *   - Chaque valeur est une chaîne ; pour les valeurs complexes on stocke du JSON.  
	 *
	 *   [EN]
	 *   - Raw storage format: <c>"Key1=Value1;Key2=Value2;..."</c>  
	 *   - Each value is a string; complex values are stored as JSON.
	 * </remarks>
	 **/
	internal static class AssistantMetaDonnees {

		private static readonly JsonSerializerOptions _OptionsJson = new()
		{
			WriteIndented = false,
			PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
			PropertyNameCaseInsensitive = true
		};

		/**
		 * <summary>
		 *   [FR] Construit une chaîne MetaGlobale à partir d’un ensemble de paires (clé, valeur).  
		 *   [EN] Builds a MetaGlobale string from a set of (key, value) pairs.
		 * </summary>
		 * <param name="Entrees">
		 *	 [FR] Paires (clé, valeur) à inclure dans la Meta.
		 *	 [EN] (key, value) pairs to include in the Meta.
		 * </param>
		 */
		public static string Construire(params (string Cle, object? Valeur)[] Entrees) {

			if(Entrees is null || Entrees.Length == 0)
				return string.Empty;

			StringBuilder sb = new();

			foreach((string Cle, object? Valeur) in Entrees) {

				if(string.IsNullOrWhiteSpace(Cle))
					continue;

				string? ValeurTexte = ConvertirValeurEnTexte(Valeur);
				if(ValeurTexte is null)
					continue;

				if(sb.Length > 0)
					sb.Append(';');

				sb.Append(Cle);
				sb.Append('=');
				sb.Append(ValeurTexte);
			}

			return sb.ToString();
		}

		/**
		 * <summary>
		 *   [FR] Parse une chaîne MetaGlobale en dictionnaire clé → valeur brute.  
		 *   [EN] Parses a MetaGlobale string into a key → raw value dictionary.
		 * </summary>
		 * <param name="MetaDonees">
		 *	 [FR] Chaîne MetaDonées à parser.
		 *	 [EN] MetaData string to parse.
		 * </param>
		 */
		public static Dictionary<string, string> Parser(string? MetaDonees) {

			Dictionary<string, string> Resultat = new(StringComparer.Ordinal);

			if(string.IsNullOrWhiteSpace(MetaDonees))
				return Resultat;

			string[] Paires = MetaDonees.Split(';', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);

			foreach(string Paire in Paires) {

				int Pos = Paire.IndexOf('=', StringComparison.Ordinal);
				if(Pos <= 0) // juste: pas de '=' ou clé vide
					continue;

				string Cle = Paire[..Pos].Trim();
				string Valeur = (Pos == Paire.Length - 1) ? string.Empty : Paire[(Pos + 1)..].Trim();

				if(Cle.Length == 0)
					continue;

				Resultat[Cle] = Valeur;
			}

			return Resultat;
		}

		/**
		 * <summary>
		 *   [FR] Tente de désérialiser la valeur associée à <paramref name="Cle"/> en JSON typé.  
		 *   [EN] Tries to deserialize the value associated with <paramref name="Cle"/> as typed JSON.
		 * </summary>
		 * <param name="Meta">
		 *	 [FR] Dictionnaire clé → valeur brute.
		 *	 [EN] Key → raw value dictionary.
		 * </param>
		 * <param name="Cle">
		 *	 [FR] Clé à lire.
		 *	 [EN] Key to read.
		 * </param>
		 * <param name="Valeur">
		 *	 [FR] Valeur désérialisée (ou <c>default</c> en cas d’échec).
		 *	 [EN] Deserialized value (or <c>default</c> on failure).
		 * </param>
		 */
		public static bool LireJson<T>(IDictionary<string, string> Meta, string Cle, out T? Valeur) {

			Valeur = default;

			if(Meta is null || !Meta.TryGetValue(Cle, out string? Brut))
				return false;

			if(string.IsNullOrWhiteSpace(Brut))
				return false;

			try {
				Valeur = JsonSerializer.Deserialize<T>(Brut, _OptionsJson);
				return Valeur is not null;
			}
			catch {
				return false;
			}
		}

		/**
		 * <summary>
		 *   [FR] Convertit une valeur typée en texte pour MetaGlobale (primitif ou JSON).  
		 *   [EN] Converts a typed value to text for MetaGlobale (primitive or JSON).
		 * </summary>
		 * <param name="Valeur">
		 *	 [FR] Valeur à convertir.
		 *	 [EN] Value to convert.
		 * </param>
		 */
		private static string? ConvertirValeurEnTexte(object? Valeur) {

			if(Valeur is null)
				return null;

			// Primitifs / simples
			switch(Valeur) {

				case string s:
				return s;

				case bool b:
				return b ? "true" : "false";

				case byte or sbyte or short or ushort or int or uint or long or ulong or float or double or decimal:
				return Convert.ToString(Valeur, CultureInfo.InvariantCulture);

				case DateTime dt:
				return dt.ToString("O", CultureInfo.InvariantCulture); // ISO 8601

				case DateTimeOffset dto:
				return dto.ToString("O", CultureInfo.InvariantCulture);

				case Enum e:
				return e.ToString();

				default:
				// Complexe → JSON
				return JsonSerializer.Serialize(Valeur, _OptionsJson);
			}
		}

		/**
		 * <summary>
		 *   [FR] Construit un <b>objet</b> JSON à partir de paires (clé, valeur).  
		 *   [EN] Builds a JSON <b>object</b> from (key, value) pairs.
		 * </summary>
		 * <param name="Membres">
		 *	 [FR] Paires (clé, valeur) à inclure dans l’objet.
		 *	 [EN] (key, value) pairs to include in the object.
		 * </param>
		 * <remarks>
		 *   [FR] Peut être passé directement comme valeur à <see cref="Construire"/>.  
		 *   [EN] Can be passed directly as a value to <see cref="Construire"/>.
		 * </remarks>
		 */
		public static object AjouterObjet(params (string Cle, object? Valeur)[] Membres) {

			Dictionary<string, object?> Obj = new(StringComparer.Ordinal);

			if(Membres is null)
				return Obj;

			foreach((string Cle, object? Valeur) in Membres) {

				if(string.IsNullOrWhiteSpace(Cle))
					continue;

				Obj[Cle] = Valeur;
			}

			return Obj;
		}

		/**
		 * <summary>
		 *   [FR] Construit un <b>tableau</b> JSON à partir d’une liste de valeurs.  
		 *   [EN] Builds a JSON <b>array</b> from a list of values.
		 * </summary>
		 * <param name="Elements">
		 *	 [FR] Éléments à inclure dans le tableau.
		 *	 [EN] Elements to include in the array.
		 * </param>
		 * <remarks>
		 *   [FR] Les éléments peuvent être des primitives, objets, tableaux, etc.  
		 *   [EN] Elements can be primitives, objects, arrays, etc.
		 * </remarks>
		 */
		public static object AjouterTableau(params object?[] Elements) => Elements ?? Array.Empty<object?>();
	}
}
