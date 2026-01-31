namespace SistemaChamados.Interfaces;

public interface IEncerravel
{
    void Encerrar(string motivo);
    bool EstaEncerrado();
}