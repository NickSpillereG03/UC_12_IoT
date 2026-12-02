programa {
  funcao inicio() {
        inteiro leitura = 0, bateria, sensor = 7
        escreva("Digite a quantidade de bateria que possui no dispositivo (em %): ")
        leia(bateria)
        enquanto (bateria >= 7)
        { 
          leitura = leitura + 1
          bateria = bateria - sensor
          escreva("Leitura ", leitura, ". Carga restante: ", bateria, "%.\n")
        }
        escreva("\nFim das leituras\n")
        escreva("Total de leituras feitas: ", leitura, ".\n")
        escreva("Bateria restante: ", bateria, "%.\n")
  }
}
