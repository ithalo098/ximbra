namespace SistemaChamados.Interfaces;

public interface IAtribuivel
{
    bool EstaDisponivel { get; }
    void Atribuir();
    void Liberar();
}