public class IMC
{
    public double peso { get; set; }
    public double altura { get; set; }
    public double imc { get; private set; }
    public string categoria { get; private set; }

    public void Calcular_IMC()
    {
        imc = peso / (altura * altura);
    }

    public void Classificar_IMC()
    {
        if (imc < 18.5)
            categoria = "Abaixo do peso";
        else if (imc < 25)
            categoria = "Peso normal";
        else if (imc < 30)
            categoria = "Sobrepeso";
        else if (imc < 35)
            categoria = "Obesidade Grau I";
        else if (imc < 40)
            categoria = "Obesidade Grau II";
        else
            categoria = "Obesidade Grau III";
    }
}
