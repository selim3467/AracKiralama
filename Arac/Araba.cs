using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics.Metrics;
using System.Linq;
using System.Numerics;
using System.Runtime.Intrinsics.Arm;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace Proje_1.Models
{
    internal class Araba
    {
        //Plaka(benzersiz olmalı) get - arba class olcak -metot içerisinde eklet.
        //Marka string get
        //Model string get
        //Yıl int
        //Yakıt Türü string
        //Kilometre int set
        //Kiralık Durumu(Araç kirada mı?) bool  

        private string _plaka;
        private string _marka;
        private string _model;
        private int _yil;
        private string _yakitTuru;
        private int _km;
        private bool _kiralikDurumu;
        private int _aracUcret;
        private int _gun;

        public static List<Araba> arabalar = new List<Araba>();


        public string Plaka
        {
            get { return _plaka; }
            set
            {
                if (!(value.Length >= 7 && value.Length <= 8))
                {
                    throw new Exception("Plaka geçerli değerler arasında değil!!!");
                }
                bool plakaVar = false;

                foreach (var araba in arabalar)
                {
                    if (araba.Plaka == value)
                    {
                        plakaVar = true;
                        break;
                    }
                }

                if (plakaVar)
                    throw new Exception("Bu plaka zaten mevcut. Farklı bir plaka giriniz.");
                else
                    _plaka = value;
            }
        }

        public string Marka
        {
            private get { return _marka.ToLower(); }
            set
            {
                if (!string.IsNullOrEmpty(value) && value.Length < 50)
                    _marka = value.ToLower();
                else
                    throw new Exception("Marka boş geçilemez veya 50 karakterden büyük olamaz.");
            }
        }

        public string Model
        {
            private get { return _model.ToLower(); }
            set
            {
                if (!string.IsNullOrEmpty(value) && value.Length < 50)
                    _model = value.ToLower();
                else
                    throw new Exception("Model boş geçilemez veya 50 karakterden büyük olamaz.");
            }
        }

        public int Yil
        {
            private get { return _yil; }
            set
            {
                if (value <= DateTime.Now.Year && value >= DateTime.Now.Year - 50)
                    _yil = value;
                else
                    throw new Exception("Geçersiz bir tarih girdiniz.");
            }
        }

        public string YakitTuru
        {
            get { return _yakitTuru; }
            set
            {
                if (value == "benzin" || value == "dizel" || value == "elektrik" || value == "lpg")
                    _yakitTuru = value;
                else
                    throw new Exception("Geçersiz bir yakıt türü girdiniz!!!");
            }
        }

        public int Km
        {
            get { return _km; }
            set
            {
                if (value <= 0)
                    value = 0;
                _km = value;
            }
        }

        public bool Kiralık
        {
            get { return _kiralikDurumu; }
            set { _kiralikDurumu = value; }
        }

        public int AracUcret
        {
            private get { return _aracUcret; }
            set
            {
                if (value < 0)
                    throw new Exception("Pozitif bir değer giriniz!!!");
                _aracUcret = value;
            }
        }

        public int Gun
        {
            get { return _gun; }
            set
            {
                if (value < 0)
                    throw new Exception("Pozitif bir değer giriniz!!!");
                _gun = value;
            }
        }

        public double ToplamUcret()
        {
            return Gun * AracUcret;
        }

        public string ArabaBilgi()
        {
            string bilgi = $"Plaka: {Plaka}, Marka: {Marka}, Model: {Model}, Yıl: {Yil}, Yakıt Türü: {YakitTuru}, Km: {Km}, Kiralık Durumu: {Kiralık}, Kaç Gün Kiralandı: {Gun}, Toplam Ucret: {ToplamUcret()}";
            bilgi += "\n********************************";
            return bilgi;
        }


    }
}
