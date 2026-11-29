using System;

namespace YMH219_NotepadApp
{
    public class Not
    {
        public string Baslik { get; set; }
        public string Icerik { get; set; }
        public DateTime OlusturmaTarihi { get; set; }
        public DateTime DuzenlemeTarihi { get; set; }

        public override string ToString()
        {
            return $"{Baslik} ({DuzenlemeTarihi:dd.MM.yyyy HH:mm})";
        }
    }
}