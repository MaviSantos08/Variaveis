// See https://aka.ms/new-console-template for more information
Console.WriteLine("Hello, World!");

//string para armazenar texto
string nome = "Mavi Santos";

//tipo de variavel para valores inteiros: 1,2,3,et...
int idade = 16;

//tipo de variável para valores decimais: 1.5, 2.5, etc...
float altura = 1.52f;  
double preco = 200.00;
decimal saldo = 1000.50m;

//tipo de variável para valores lógicos: true ou false 
bool estudante = true;

//tipo de variável para valores únicos: 'A', 'B', 'C' etc...
char genero = 'F';

//tipo de variavel para valores constantes: PI = 3.14
const double pi = 3.14;

Console.WriteLine(nome);
//forma 1 - Interpolação de string
Console.WriteLine($"O {nome} tem {idade} anos ");
//forma 2 - Concatenação de string 
Console.WriteLine("O" + nome + " tem " + idade + " anos. ";

// Utilizando \n  para pular uma linha 
// Semelhante  ao <br> do HTML que já utilizamos 
Console.WriteLine($"\n O valor de pi é: {pi}";

