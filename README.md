# Menu cálculo de media e de temperatura 
Este é um programa de console em C# que apresenta um menu interativo com opções para calcular a média de notas e converter temperaturas de Celsius para Fahrenheit.

---
## 💻 Recursos
Menu interativo: A interface de linha de comando é fácil de usar e guia o usuário através das opções disponíveis.
Cálculo de Média: Calcula a média de três notas e informa se o aluno foi "Aprovado" (média >= 7) ou "Reprovado".
Conversor de Temperatura: Converte uma temperatura de graus Celsius (°C) para Fahrenheit (°F).
Validação de entrada: O programa lida com entradas inválidas (não numéricas) para evitar erros de execução.

---
## ⚙️ Requisitos
.NET SDK instalado.

---
## 🔎Como Executar
Siga estas instruções para compilar e rodar o programa em seu ambiente:
- Clone o repositório para sua máquina local:
git clone https://github.com/Henrique-XSuper/Menu_interativo.git

---

## ⚒️ Funcionalidades
1. Calcular Média
Esta opção solicita ao usuário a entrada de três notas. Em seguida, calcula a média dessas notas e informa se o resultado é de aprovação ou reprovação.
2. Converter Temperatura
Esta opção solicita uma temperatura em graus Celsius. Após a entrada, ela converte e exibe o valor equivalente em Fahrenheit.
0. Sair
Encerra a execução do programa.

---

## 🌳Estrutura do Código
Main(): Contém a lógica principal do programa, gerenciando o menu e a navegação entre as diferentes funcionalidades.<br>
CalcularMedia(): Método responsável por solicitar as notas, calcular a média e exibir o resultado.<br>
ConverterTemperatura(): Método que lida com a entrada da temperatura em Celsius, realiza a conversão e mostra o resultado.<br>
