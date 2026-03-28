using System;
using System.Collections.Generic;
using System.Net;
using System.Text;
using System.Xml.Serialization;

namespace Modul4_103022400048
{
    internal class KodePaket
    {
        String[] nama = { "Basic", "Standard", "Unlimited", "Gaming", "Streaming", "Family", "Business", "Student", "Traveler" };
        String[] kode = { "P201", "P202", "P203", "P204", "P205", "P206", "P207", "P208", "P209", "P210" };

        String getKodePaket(String namaPaket)
        {
            for (int i = 0; i < nama.Length; i++)
            {
                if (namaPaket != null && nama[i].Equals(namaPaket))
                {
                    return kode[i];
                }
            }
            return "Kode tidak ditemukan";
        }
    }
}