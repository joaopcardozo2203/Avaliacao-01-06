using System;
using System.Collections.Generic;
using avaliação_290526;
using avaliação_290526.Models;
using avaliação_290526.SistemaRotina.Interfaces;

List<IRotina> rotinas = new List<IRotina> 
{
    new Limpeza(),
    new Memoria(),
    new Backup(),
    new Organizador(),
    new Diagnostico()
};

List<string> logs = new List<string>();

while (true) 
{
    try 
    {
        Console.Clear();
        Console.WriteLine("=============================================");
        Console.WriteLine("       SISTEMA DE ROTINA INTELIGENTE        ");
        Console.WriteLine("=============================================");
        Console.WriteLine("1 - Executar Limpeza");
        Console.WriteLine("2 - Monitorar Memória");
        Console.WriteLine("3 - Fazer Backup");
        Console.WriteLine("4 - Organizar Arquivos");
        Console.WriteLine("5 - Diagnóstico");
        Console.WriteLine("---------------------------------------------");
        Console.WriteLine("6 - EXECUTAR TODAS AS ROTINAS");
        Console.WriteLine("7 - EXIBIR LOGS DO SISTEMA");
        Console.WriteLine("0 - SAIR");
        Console.WriteLine("=============================================");
        Console.Write("Escolha uma opção: ");

        int op = int.Parse(Console.ReadLine());

        if (op == 0) break;

        if (op == 7) {
            Console.WriteLine("\n--- HISTÓRICO DE EXECUÇÕES ---");
            if (logs.Count == 0) Console.WriteLine("Nenhum log gerado ainda.");
            logs.ForEach(l => Console.WriteLine(l));
            Console.WriteLine("\nPressione qualquer tecla para voltar...");
            Console.ReadKey();
            continue;
        }

        if (op == 6) {
            foreach (var r in rotinas) {
                r.Executar();
                logs.Add($"[{DateTime.Now:HH:mm:ss}] Sucesso: {r.ObterDescricao()}");
            }
        } 
        else if (op >= 1 && op <= 5) {
            var selecionada = rotinas[op - 1];
            selecionada.Executar();
            logs.Add($"[{DateTime.Now:HH:mm:ss}] Sucesso: {selecionada.ObterDescricao()}");
        }
        else {
            Console.WriteLine("Opção inválida!");
        }

        Console.WriteLine("\nOperação finalizada. Pressione Enter para continuar...");
        Console.ReadKey();
    } 
    catch (Exception ex) 
    {
        Console.WriteLine($"\n[ERRO] Entrada inválida! Use apenas números. Detalhes: {ex.Message}");
        Console.WriteLine("Pressione qualquer tecla para tentar novamente...");
        Console.ReadKey();
    }
}