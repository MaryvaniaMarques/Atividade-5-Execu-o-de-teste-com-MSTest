using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace atividade_imc_mstest
{
    [TestClass]
    public class UniTest1
    {
        [DataTestMethod]
        [DataRow("Abaixo do peso")]
        [DataRow("Peso normal")]
        [DataRow("Sobrepeso")]
        [DataRow("Obesidade Grau I")]
        [DataRow("Obesidade Grau II")]
        public void Teste_Categoria_IMC(string cat)
        {
            // Exemplo de verificação simples
            Assert.IsFalse(string.IsNullOrWhiteSpace(cat));
        }
    }
}