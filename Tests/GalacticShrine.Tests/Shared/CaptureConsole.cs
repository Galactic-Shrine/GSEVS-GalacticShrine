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
using System.Globalization;
using System.IO;

namespace GalacticShrine.Tests.Shared;

/**
 * <summary>
 *   [FR] Capture la sortie console et restaure l'état console après le test.
 *   [EN] Captures console output and restores console state after the test.
 * </summary>
 **/
public sealed class CaptureConsole : IDisposable {

	private readonly TextWriter _AncienneSortie;
	private readonly ConsoleColor _AncienArrierePlan;
	private readonly ConsoleColor _AncienPremierPlan;
	private readonly StringWriter _Sortie;

	public CaptureConsole() {

		_AncienneSortie = Console.Out;
		_AncienArrierePlan = Console.BackgroundColor;
		_AncienPremierPlan = Console.ForegroundColor;
		_Sortie = new StringWriter(CultureInfo.InvariantCulture);

		Console.SetOut(_Sortie);
	}

	public string Texte => _Sortie.ToString();

	public void Dispose() {

		Console.SetOut(_AncienneSortie);
		_Sortie.Dispose();

		try {

			Console.BackgroundColor = _AncienArrierePlan;
			Console.ForegroundColor = _AncienPremierPlan;
		}
		catch(IOException) {
		}
		catch(PlatformNotSupportedException) {
		}
	}
}
