//estrutura condicional de login ou sla oq resenhaxx
string usuario = "admin";
string senha  = "Teste123@";
string user, password = "";
bool autenticacao = false;

   //esse while é pra voltar caso eu errar
while(autenticacao == false ){
    Console.WriteLine("Digite o usuário:");
    user = Console.ReadLine() ?? "";

    Console.WriteLine("Digite a senha:");
    password = Console.ReadLine() ?? "";


    if (usuario == user && senha == password)
        {
            //abre o site ou seja lá oq for
            Console.WriteLine("Bem-Vindo(a) ao melhor sistema da história");
            autenticacao = true;
        }
    else
    {
            //caso der errado né po
            Console.WriteLine ("Senha E(Ou) Usuário Errados. Tente novamente!");
            autenticacao = false;
    }
}