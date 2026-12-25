namespace Ders13a
{
    public class Dosya
    {
		public delegate void BildirEventHandler(object sender, BildirEventArgs e);
		public event BildirEventHandler? DosyaOzelligiDegisti;


		private string? ad;

		public string? Ad
		{
			get { return ad; }
			set 
			{ 
				if(ad != value && DosyaOzelligiDegisti != null)
					DosyaOzelligiDegisti(this, new BildirEventArgs("Ad", ad, value));
				ad = value; 
			}
		}

		private long boyut;

		public long Boyut
		{
			get { return boyut; }
			set 
			{
				if (boyut != value && DosyaOzelligiDegisti != null)
					DosyaOzelligiDegisti(this, new BildirEventArgs("Boyut", boyut, value));
				boyut = value; 
			}
		}

		private DateTime erisim;

		public DateTime Erisim
		{
			get { return erisim; }
			set 
			{
				if (erisim != value && DosyaOzelligiDegisti != null)
					DosyaOzelligiDegisti(this, new BildirEventArgs("Erisim", erisim, value));
				erisim = value; 
			}
		}

	}
}
