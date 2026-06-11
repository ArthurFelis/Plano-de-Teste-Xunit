using Xunit;
using Calculadora_IMC_WEB.Services;

namespace Plano_de_Teste;

public class UnitTest1
{
    [Fact]
    public void CalcularIMC_PesoNormal()
    {
        var servico = new ImcCalculatorService();


        double peso = 70.0;
        double altura = 1.75; 


        var resultado = servico.CalcularImc(peso, altura);


        Assert.Equal(22.86, Math.Round(resultado.Imc, 2));
    }


    [Fact]
    public void CalcularIMC_AbaixoDoPeso()
    {
        var servico = new ImcCalculatorService();


        double peso = 50.0;
        double altura = 1.75;


        var resultado = servico.CalcularImc(peso, altura);


        Assert.Equal(16.33, Math.Round(resultado.Imc, 2));
    }


    [Fact]
    public void CalcularIMC_Sobrepeso()
    {
        var servico = new ImcCalculatorService();


        double peso = 85.0;
        double altura = 1.75;


        var resultado = servico.CalcularImc(peso, altura);


        Assert.Equal(27.76, Math.Round(resultado.Imc, 2));
    }


    [Fact]
    public void CalcularIMC_Obesidade()
    {
        var servico = new ImcCalculatorService();


        double peso = 110.0;
        double altura = 1.75;


        var resultado = servico.CalcularImc(peso, altura);


        Assert.Equal(35.92, Math.Round(resultado.Imc, 2));
    }

    // Classificação dos pesos
    [Fact]
    public void ObterClassificacao_AbaixoDoPeso()
    {
        var servico = new ImcCalculatorService();


        double imc = 17.5;


        string classificacao = servico.ObterClassificacao(imc);


        Assert.Equal("Abaixo do peso", classificacao);
    }


    [Fact]
    public void ObterClassificacao_PesoNormal()
    {
        var servico = new ImcCalculatorService();


        double imc = 22.0;


        string classificacao = servico.ObterClassificacao(imc);


        Assert.Equal("Peso normal", classificacao);
    }


    [Fact]
    public void ObterClassificacao_Sobrepeso()
    {
        var servico = new ImcCalculatorService();


        double imc = 27.5;


        string classificacao = servico.ObterClassificacao(imc);


        Assert.Equal("Sobrepeso", classificacao);
    }


    [Fact]
    public void ObterClassificacao_Obesidade()
    {
        var servico = new ImcCalculatorService();


        double imc = 35.0;


        string classificacao = servico.ObterClassificacao(imc);


        Assert.Equal("Obesidade Grau II", classificacao);
    }

}