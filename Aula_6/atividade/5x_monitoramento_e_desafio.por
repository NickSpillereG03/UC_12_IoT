programa {
  funcao inicio() {
    inteiro temp, n = 0, menor = -999, i, maior = 999
    escreva("Coloque a Temperatura abaixo (0 para sair): ")
    leia(temp)
    enquanto(temp != 0) {
     se(temp >26){
      n++
      escreva("Está quente.\n")
     }
     senao se (temp <18) {
      n++
      escreva("Está frio.\n")
    } senao {
      n++
      escreva("Temperatura Confortável.\n")
    } 

    para (i = 1; i <= n; i++)
			{
				se (n == 1)
				{
					menor = temp
				}
				senao se (temp < menor)
				{
					menor = temp
				}
			}

      para (i = 1; i <= n; i++)
			{
				se (n == 1)
				{
					maior = temp
				}
				senao se (temp > maior)
				{
					maior = temp
				}
			}
    escreva("Coloque a Temperatura abaixo (0 para sair): ")
    leia(temp)
    }
  escreva("Programa parado. O total de leituras foi de " ,n, ". \nA menor temperatura é de " ,menor, "ºC.\nA maior temperatura é de " ,maior, "ªC.")
  }
}
