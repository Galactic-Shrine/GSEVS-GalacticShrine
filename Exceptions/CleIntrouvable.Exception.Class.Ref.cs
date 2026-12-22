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
using System.Collections.Generic;
using System.Runtime.Serialization;
using GalacticShrine.Properties;

namespace GalacticShrine.Exceptions {

	/**
	 * <summary>
	 *   [FR] Exception levée lorsqu'une clé est introuvable.
	 *   [EN] Exception thrown when a key cannot be found.
	 * </summary>
	 * <remarks>
	 *   [FR] Version localisée de <see cref="KeyNotFoundException"/> avec conservation optionnelle de la clé recherchée.
	 *   [EN] Localized version of <see cref="KeyNotFoundException"/> while optionally preserving the requested key.
	 * </remarks>
	 **/
	[Serializable]
	public class GsCleIntrouvableException : KeyNotFoundException {

		/**
		 * <summary>
		 *   [FR] Nom utilisé pour sérialiser la clé introuvable.
		 *   [EN] Name used to serialize the missing key.
		 * </summary>
		 **/
		private const string NomSerializationCle = "Cle";

		/**
		 * <summary>
		 *   [FR] Message par défaut de l'exception.
		 *   [EN] Default exception message.
		 * </summary>
		 **/
		private static readonly string MessageParDefaut = Resources.CleIntrouvable;

		/**
		 * <summary>
		 *   [FR] Obtient la clé introuvable, lorsqu'elle est connue.
		 *   [EN] Gets the missing key, when it is known.
		 * </summary>
		 **/
		public string? Cle { get; }

		/**
		 * <summary>
		 *   [FR] Crée une nouvelle instance avec un message par défaut.
		 *   [EN] Creates a new instance with a default message.
		 * </summary>
		 **/
		public GsCleIntrouvableException() : base(MessageParDefaut) {

		}

		/**
		 * <summary>
		 *   [FR] Crée une nouvelle instance avec un message personnalisé.
		 *   [EN] Creates a new instance with a custom message.
		 * </summary>
		 * <param name="Message">
		 *   [FR] Message décrivant l'erreur.
		 *   [EN] Message describing the error.
		 * </param>
		 **/
		public GsCleIntrouvableException(string? Message) : base(NormaliserLeMessage(Message)) {

		}

		/**
		 * <summary>
		 *   [FR] Crée une nouvelle instance avec un message formaté via string.Format.
		 *   [EN] Creates a new instance with a message formatted through string.Format.
		 * </summary>
		 * <param name="Format">
		 *   [FR] Format du message d'erreur.
		 *   [EN] Error message format.
		 * </param>
		 * <param name="Arguments">
		 *   [FR] Arguments injectés dans le format du message.
		 *   [EN] Arguments injected into the message format.
		 * </param>
		 **/
		public GsCleIntrouvableException(string? Format, params object?[] Arguments) : base(FormaterLeMessage(Format, Arguments)) {

		}

		/**
		 * <summary>
		 *   [FR] Crée une nouvelle instance avec la clé introuvable et un message personnalisé.
		 *   [EN] Creates a new instance with the missing key and a custom message.
		 * </summary>
		 * <param name="NomDeCle">
		 *   [FR] Clé recherchée.
		 *   [EN] Requested key.
		 * </param>
		 * <param name="Message">
		 *   [FR] Message décrivant l'erreur.
		 *   [EN] Message describing the error.
		 * </param>
		 **/
		public GsCleIntrouvableException(string? NomDeCle, string? Message) : base(CreerLeMessageAvecLaCle(NomDeCle, NormaliserLeMessage(Message))) {

			Cle = NomDeCle;
		}

		/**
		 * <summary>
		 *   [FR] Crée une nouvelle instance avec la clé introuvable et un message formaté via string.Format.
		 *   [EN] Creates a new instance with the missing key and a message formatted through string.Format.
		 * </summary>
		 * <param name="NomDeCle">
		 *   [FR] Clé recherchée.
		 *   [EN] Requested key.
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
		public GsCleIntrouvableException(string? NomDeCle, string? Format, params object?[] Arguments) 
			: base(CreerLeMessageAvecLaCle(NomDeCle, FormaterLeMessage(Format, Arguments))) {

			Cle = NomDeCle;
		}

		/**
		 * <summary>
		 *   [FR] Crée une nouvelle instance avec un message personnalisé et une exception interne.
		 *   [EN] Creates a new instance with a custom message and an inner exception.
		 * </summary>
		 * <param name="Message">
		 *   [FR] Message décrivant l'erreur.
		 *   [EN] Message describing the error.
		 * </param>
		 * <param name="ExceptionInterne">
		 *   [FR] Exception interne à l'origine de l'erreur.
		 *   [EN] Inner exception that caused the error.
		 * </param>
		 **/
		public GsCleIntrouvableException(string? Message, Exception? ExceptionInterne) : base(NormaliserLeMessage(Message), ExceptionInterne) {

		}

		/**
		 * <summary>
		 *   [FR] Crée une nouvelle instance avec une exception interne et un message formaté via string.Format.
		 *   [EN] Creates a new instance with an inner exception and a message formatted through string.Format.
		 * </summary>
		 * <param name="ExceptionInterne">
		 *   [FR] Exception interne à l'origine de l'erreur.
		 *   [EN] Inner exception that caused the error.
		 * </param>
		 * <param name="Format">
		 *   [FR] Format du message d'erreur.
		 *   [EN] Error message format.
		 * </param>
		 * <param name="Arguments">
		 *   [FR] Arguments injectés dans le format du message.
		 *   [EN] Arguments injected into the message format.
		 * </param>
		 **/
		public GsCleIntrouvableException(Exception? ExceptionInterne, string? Format, params object?[] Arguments) 
			: base(FormaterLeMessage(Format, Arguments), ExceptionInterne) {

		}

		/**
		 * <summary>
		 *   [FR] Crée une nouvelle instance avec la clé introuvable, un message personnalisé et une exception interne.
		 *   [EN] Creates a new instance with the missing key, a custom message, and an inner exception.
		 * </summary>
		 * <param name="NomDeCle">
		 *   [FR] Clé recherchée.
		 *   [EN] Requested key.
		 * </param>
		 * <param name="Message">
		 *   [FR] Message décrivant l'erreur.
		 *   [EN] Message describing the error.
		 * </param>
		 * <param name="ExceptionInterne">
		 *   [FR] Exception interne à l'origine de l'erreur.
		 *   [EN] Inner exception that caused the error.
		 * </param>
		 **/
		public GsCleIntrouvableException(string? NomDeCle, string? Message, Exception? ExceptionInterne) 
			: base(CreerLeMessageAvecLaCle(NomDeCle, NormaliserLeMessage(Message)), ExceptionInterne) {

			Cle = NomDeCle;
		}

		/**
		 * <summary>
		 *   [FR] Crée une nouvelle instance avec la clé introuvable, un message formaté via string.Format et une exception interne.
		 *   [EN] Creates a new instance with the missing key, a message formatted through string.Format, and an inner exception.
		 * </summary>
		 * <param name="NomDeCle">
		 *   [FR] Clé recherchée.
		 *   [EN] Requested key.
		 * </param>
		 * <param name="Format">
		 *   [FR] Format du message décrivant l'erreur.
		 *   [EN] Format of the message describing the error.
		 * </param>
		 * <param name="ExceptionInterne">
		 *   [FR] Exception interne à l'origine de l'erreur.
		 *   [EN] Inner exception that caused the error.
		 * </param>
		 * <param name="Arguments">
		 *   [FR] Arguments injectés dans le format du message.
		 *   [EN] Arguments injected into the message format.
		 * </param>
		 **/
		public GsCleIntrouvableException(string? NomDeCle, string? Format, Exception? ExceptionInterne, params object?[] Arguments) 
			: base(CreerLeMessageAvecLaCle(NomDeCle, FormaterLeMessage(Format, Arguments)), ExceptionInterne) {

			Cle = NomDeCle;
		}

		/**
		 * <summary>
		 *   [FR] Crée une nouvelle instance lors de la désérialisation.
		 *   [EN] Creates a new instance during deserialization.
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
		protected GsCleIntrouvableException(SerializationInfo Info, StreamingContext Contexte) : base(Info, Contexte) {

			Cle = Info.GetString(NomSerializationCle);
		}
#pragma warning restore SYSLIB0051

		/**
		 * <summary>
		 *   [FR] Définit les données de sérialisation de l'exception.
		 *   [EN] Sets the serialization data of the exception.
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
#pragma warning disable CS0672
#pragma warning disable SYSLIB0051
		public override void GetObjectData(SerializationInfo Info, StreamingContext Contexte) {

			base.GetObjectData(Info, Contexte);
			Info.AddValue(NomSerializationCle, Cle, typeof(string));
		}
#pragma warning restore SYSLIB0051
#pragma warning restore CS0672

		/**
		 * <summary>
		 *   [FR] Crée un message qui contient la clé introuvable lorsque celle-ci est connue.
		 *   [EN] Creates a message containing the missing key when it is known.
		 * </summary>
		 * <param name="NomDeCle">
		 *   [FR] Clé recherchée.
		 *   [EN] Requested key.
		 * </param>
		 * <param name="Message">
		 *   [FR] Message décrivant l'erreur.
		 *   [EN] Message describing the error.
		 * </param>
		 * <returns>
		 *   [FR] Message enrichi avec la clé introuvable.
		 *   [EN] Message enriched with the missing key.
		 * </returns>
		 **/
		private static string CreerLeMessageAvecLaCle(string? NomDeCle, string Message) {

			if(string.IsNullOrWhiteSpace(NomDeCle)) {

				return Message;
			}

			return string.Format("{0} Clé : « {1} ».", Message, NomDeCle);
		}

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
		 * <param name="Message">
		 *   [FR] Message à normaliser.
		 *   [EN] Message to normalize.
		 * </param>
		 * <returns>
		 *   [FR] Message non vide.
		 *   [EN] Non-empty message.
		 * </returns>
		 **/
		private static string NormaliserLeMessage(string? Message) => string.IsNullOrWhiteSpace(Message) ? MessageParDefaut : Message;
	}
}
