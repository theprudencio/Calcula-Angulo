using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CalculaAngulo
{
    internal class CalculaAngulo
    {
        private string grau;
        private string seno;
        private string cosseno;
        private string tangente;
        private string secante;

        //public CalculaAngulo()
        //{
        //    grau = (float.Parse(grau) * Math.PI / 180).ToString();
        //}

        public void setGrau(string _grau) { grau = _grau; }
        public string getGrau() { return grau; }

        //public void setSeno(string _seno) { seno = _seno; }
        //public void setCos(string _cosseno) { cosseno = _cosseno;}
        //public void setTag(string _tangente) { tangente = _tangente;}
        //public void setSec(string _secante) { secante = _secante;}

        //public string getSeno() {  return seno; }
        //public string getCos() { return cosseno; }
        //public string getTag() { return tangente; }
        //public string getSec() { return secante; }

        public string calculaSeno(string radianos) { return (Math.Sin(float.Parse(radianos))).ToString(); }
        public string calculaCos(string radianos) { return (Math.Cos(float.Parse(radianos))).ToString(); }
        public string calculaTag(string radianos) { return (Math.Tan(float.Parse(radianos))).ToString(); }
        public string calculaSec(string radianos) { return Math.Cos(float.Parse(radianos)) != 0 ? (1 / Math.Cos(float.Parse(radianos))).ToString() : "Não tem"; }

    }
}
