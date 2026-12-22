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

#nullable enable
using System;
using System.Runtime.Serialization;
using GalacticShrine.Properties;

namespace GalacticShrine.Exceptions {

	/**
	 * <summary>
	 *   [FR] Exception levée lorsqu'un argument obligatoire reçoit une valeur nulle.
	 *   [EN] Exception thrown when a required argument receives a null value.
	 * </summary>
	 * <remarks>
	 *   [FR] Version localisée de <see cref="ArgumentNullException"/> avec conservation du nom du paramètre.
	 *   [EN] Localized version of <see cref="ArgumentNullException"/> while preserving the parameter name.
	 * </remarks>
	 **/
	[Serializable]
	public class GsArgumentNulException : ArgumentNullException {

		/**
		 * <summary>
		 *   [FR] Message par défaut de l'exception.
		 *   [EN] Default exception message.
		 * </summary>
		 **/
		private static readonly string MessageParDefaut = Resources.ArgumentNul;

		/**
		 * <summary>
		 *   [FR] Obtient le nom du paramètre à l'origine de l'erreur.
		 *   [EN] Gets the name of the parameter that caused the error.
		 * </summary>
		 **/
		public string? Parametre => ParamName;

		/**
		 * <summary>
		 *   [FR] Crée une nouvelle instance avec un message par défaut.
		 *   [EN] Creates a new instance with a default message.
		 * </summary>
		 **/
		public GsArgumentNulException() : base(null, MessageParDefaut) {

		}

		/**
		 * <summary>
		 *   [FR] Crée une nouvelle instance avec le nom du paramètre nul.
		 *   [EN] Creates a new instance with the name of the null parameter.
		 * </summary>
		 * <param name="NomArgument">
		 *   [FR] Nom du paramètre à l'origine de l'erreur.
		 *   [EN] Name of the parameter that caused the error.
		 * </param>
		 **/
		public GsArgumentNulException(string? NomArgument) : base(NomArgument, MessageParDefaut) {

		}

		/**
		 * <summary>
		 *   [FR] Crée une nouvelle instance avec le nom du paramètre nul et un message personnalisé.
		 *   [EN] Creates a new instance with the name of the null parameter and a custom message.
		 * </summary>
		 * <param name="NomArgument">
		 *   [FR] Nom du paramètre à l'origine de l'erreur.
		 *   [EN] Name of the parameter that caused the error.
		 * </param>
		 * <param name="Message">
		 *   [FR] Message décrivant l'erreur.
		 *   [EN] Message describing the error.
		 * </param>
		 **/
		public GsArgumentNulException(string? NomArgument, string? Message) : base(NomArgument, NormaliserLeMessage(Message)) {

		}

		/**
		 * <summary>
		 *   [FR] Crée une nouvelle instance avec le nom du paramètre nul et un message formaté via string.Format.
		 *   [EN] Creates a new instance with the name of the null parameter and a message formatted through string.Format.
		 * </summary>
		 * <param name="NomArgument">
		 *   [FR] Nom du paramètre à l'origine de l'erreur.
		 *   [EN] Name of the parameter that caused the error.
		 * </param>
		 * <param name="Format">
		 *   [FR] Format du message décrivant l'erreur.
		 *   [EN] Format of the message describing the error.
		 * </param>
		 * <param name="Arguments">
		 *   [FR] Arguments injectés dans le format du message.
		 *   [EN] Arguments injected into the message format.
		 * </param>
		 **/
		public GsArgumentNulException(string? NomArgument, string? Format, params object?[] Arguments) : base(NomArgument, FormaterLeMessage(Format, Arguments)) {

		}

		/**
		 * <summary>
		 *   [FR] Constructeur de sérialisation pour la désérialisation de l'exception.
		 *   [EN] Serialization constructor for exception deserialization.
		 * </summary>
		 * <param name="Info">
		 *   [FR] Données de sérialisation.
		 *   [EN] Serialization data.
		 * </param>
		 * <param name="Contexte">
		 *   [FR] Contexte de sérialisation.
		 *   [EN] Streaming context.
		 * </param>
		 **/
#pragma warning disable SYSLIB0051
		protected GsArgumentNulException(SerializationInfo Info, StreamingContext Contexte) : base(Info, Contexte) {

		}
#pragma warning restore SYSLIB0051

		/**
		 * <summary>
		 *   [FR] Formate le message avec string.Format, ou retourne le message par défaut lorsque le format est vide.
		 *   [EN] Formats the message with string.Format, or returns the default message when the format is empty.
		 * </summary>
		 * <param name="Format">
		 *   [FR] Format du message.
		 *   [EN] Message format.
		 * </param>
		 * <param name="Arguments">
		 *   [FR] Arguments du format.
		 *   [EN] Format arguments.
		 * </param>
		 * <returns>
		 *   [FR] Message normalisé et formaté.
		 *   [EN] Normalized and formatted message.
		 * </returns>
		 **/
		private static string FormaterLeMessage(string? Format, params object?[] Arguments) {

			var Message = NormaliserLeMessage(Format);

			if(Arguments is null || Arguments.Length == 0) {

				return Message;
			}

			return string.Format(Message, Arguments);
		}

		/**
		 * <summary>
		 *   [FR] Retourne le message fourni, ou le message par défaut lorsque la valeur est vide.
		 *   [EN] Returns the provided message, or the default message when the value is empty.
		 * </summary>
		 **/
		private static string NormaliserLeMessage(string? Message) => string.IsNullOrWhiteSpace(Message) ? MessageParDefaut : Message;
	}
}
