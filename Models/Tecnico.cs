using SistemaChamados.Interfaces;

namespace SistemaChamados.Models;

public class Tecnico : Usuario, IAtribuivel
{
    public string Matricula { get; }
    private bool _disponivel = true;

    public bool EstaDisponivel => _disponivel;

    public Tecnico(int id, string nome, string email, string telefone, string matricula)
        : base(id, nome, email, telefone)
    {
        Matricula = matricula;
    }

    public void Atribuir() => _disponivel = false;
    public void Liberar() => _disponivel = true;

    public override string ToString() 
        => $"Técnico → {base.ToString()} | Matrícula: {Matricula} | Disponível: {(_disponivel ? "Sim" : "Não")}";
}