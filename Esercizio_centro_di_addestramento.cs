using System;
using static System.Console; // permette di scrivere WriteLine e ReadLine senza Console.

namespace CentroMostri
{
	// Tipi di mostro
	enum TipoMostro
	{
		Fuoco,
		Acqua,
		Erba,
		Elettrico,
		Roccia
	}

	// Livello energia
	enum LivelloEnergia
	{
		Basso,
		Medio,
		Alto
	}

	struct MostroDigitale
	{
		public int codice;
		public TipoMostro tipo;
		public LivelloEnergia energia;
		public int eta;
		public int forza;
		public string allenatore;

		// Costruttore
		public MostroDigitale(int codice, TipoMostro tipo, LivelloEnergia energia, int eta, int forza, string allenatore)
		{
			this.codice = codice;
			this.tipo = tipo;
			this.energia = energia;
			this.eta = eta;
			this.forza = forza;
			this.allenatore = allenatore;
		}

		// Restituisce true se può essere allenato
		public bool EAllenabile()
		{
			return energia != LivelloEnergia.Basso;
		}

		// Cambia allenatore
		public void CambiaAllenatore(string nuovo)
		{
			allenatore = nuovo;
		}

		// Aumenta forza senza superare 100
		public void Allena(int punti)
		{
			forza += punti;
			if (forza > 100) forza = 100;
		}

		// Restituisce la descrizione completa
		public string Descrizione()
		{
			return "Codice: " + codice +
				   " | Tipo: " + tipo +
				   " | Energia: " + energia +
				   " | Eta: " + eta +
				   " | Forza: " + forza +
				   " | Allenatore: " + allenatore;
		}
	}

	class Program
	{
		static MostroDigitale[] centro = new MostroDigitale[100]; // array di mostri
		static int quanti = 0; // numero di mostri inseriti

		static void Main(string[] args)
		{
			int scelta = 0;

			while (scelta != 8)
			{
				WriteLine("\n1 Inizializza centro");
				WriteLine("2 Allena un mostro");
				WriteLine("3 Cambia allenatore");
				WriteLine("4 Scambia allenatori");
				WriteLine("5 Visualizza tutti");
				WriteLine("6 Filtra per tipo");
				WriteLine("7 Filtra per energia");
				WriteLine("8 Esci");

				int.TryParse(ReadLine(), out scelta);

				if (scelta == 1) Inizializza();
				if (scelta == 2) AllenaMostro();
				if (scelta == 3) CambiaAllenatore();
				if (scelta == 4) ScambiaAllenatori();
				if (scelta == 5) Visualizza();
				if (scelta == 6) FiltraTipo();
				if (scelta == 7) FiltraEnergia();
			}
		}

		// Inizializza il centro con più mostri
		static void Inizializza()
		{
			WriteLine("Quanti mostri vuoi inserire?");
			int n = int.Parse(ReadLine());

			for (int i = 0; i < n; i++)
			{
				WriteLine("Codice:");
				int codice = int.Parse(ReadLine());

				WriteLine("Tipo (0-4):");
				int tipo = int.Parse(ReadLine());

				WriteLine("Energia (0=Basso,1=Medio,2=Alto):");
				int energia = int.Parse(ReadLine());

				WriteLine("Eta:");
				int eta = int.Parse(ReadLine());

				WriteLine("Forza:");
				int forza = int.Parse(ReadLine());

				WriteLine("Allenatore:");
				string allenatore = ReadLine();

				centro[quanti] = new MostroDigitale(
					codice,
					(TipoMostro)tipo,
					(LivelloEnergia)energia,
					eta,
					forza,
					allenatore
				);

				quanti++;
			}
		}

		// Allena un mostro se ha energia sufficiente
		static void AllenaMostro()
		{
			WriteLine("Codice del mostro:");
			int codice = int.Parse(ReadLine());

			for (int i = 0; i < quanti; i++)
			{
				if (centro[i].codice == codice)
				{
					if (centro[i].EAllenabile())
					{
						WriteLine("Punti da aggiungere:");
						int punti = int.Parse(ReadLine());

						MostroDigitale m = centro[i];
						m.Allena(punti);
						centro[i] = m;

						WriteLine("Mostro allenato!");
					}
					else
					{
						WriteLine("Energia troppo bassa!");
					}
					return;
				}
			}

			WriteLine("Mostro non trovato.");
		}

		// Cambia allenatore di un mostro
		static void CambiaAllenatore()
		{
			WriteLine("Codice del mostro:");
			int codice = int.Parse(ReadLine());

			WriteLine("Nuovo allenatore:");
			string nuovo = ReadLine();

			for (int i = 0; i < quanti; i++)
			{
				if (centro[i].codice == codice)
				{
					MostroDigitale m = centro[i];
					m.CambiaAllenatore(nuovo);
					centro[i] = m;
					WriteLine("Allenatore cambiato!");
					return;
				}
			}

			WriteLine("Mostro non trovato.");
		}

		// Scambia allenatori tra due mostri
		static void ScambiaAllenatori()
		{
			WriteLine("Codice primo mostro:");
			int c1 = int.Parse(ReadLine());

			WriteLine("Codice secondo mostro:");
			int c2 = int.Parse(ReadLine());

			int i1 = -1, i2 = -1;

			for (int i = 0; i < quanti; i++)
			{
				if (centro[i].codice == c1) i1 = i;
				if (centro[i].codice == c2) i2 = i;
			}

			if (i1 != -1 && i2 != -1)
			{
				string temp = centro[i1].allenatore;

				MostroDigitale m1 = centro[i1];
				MostroDigitale m2 = centro[i2];

				m1.CambiaAllenatore(m2.allenatore);
				m2.CambiaAllenatore(temp);

				centro[i1] = m1;
				centro[i2] = m2;

				WriteLine("Allenatori scambiati!");
			}
			else
			{
				WriteLine("Uno o entrambi i mostri non trovati.");
			}
		}

		// Visualizza tutti i mostri
		static void Visualizza()
		{
			for (int i = 0; i < quanti; i++)
			{
				WriteLine(centro[i].Descrizione());
			}
		}

		// Filtra per tipo
		static void FiltraTipo()
		{
			WriteLine("Tipo (0-4):");
			int tipo = int.Parse(ReadLine());

			for (int i = 0; i < quanti; i++)
			{
				if (centro[i].tipo == (TipoMostro)tipo)
					WriteLine(centro[i].Descrizione());
			}
		}

		// Filtra per energia
		static void FiltraEnergia()
		{
			WriteLine("Energia (0=Basso,1=Medio,2=Alto):");
			int energia = int.Parse(ReadLine());

			for (int i = 0; i < quanti; i++)
			{
				if (centro[i].energia == (LivelloEnergia)energia)
					WriteLine(centro[i].Descrizione());
			}
		}
	}
}

