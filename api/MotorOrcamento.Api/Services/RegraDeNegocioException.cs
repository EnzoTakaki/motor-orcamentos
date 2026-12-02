namespace MotorOrcamento.Api.Services;

// Lançada quando uma regra de negócio é violada. O tratador global (Infra/TratadorDeErros) devolve 400.
public class RegraDeNegocioException(string mensagem) : Exception(mensagem);

// Lançada quando um registro não existe. O tratador global devolve 404.
public class NaoEncontradoException(string mensagem) : Exception(mensagem);
