using Microsoft.EntityFrameworkCore;
using SalesGoalsManager.RegraDeNegocio.Dto;
using SalesGoalsManager.RegraDeNegocio.Interfaces;
using SalesGoalsManager.RegraDeNegocio.Validacoes;
using System.Collections.ObjectModel;
using System.ComponentModel.DataAnnotations;

namespace SalesGoalsManager.RegraDeNegocio.Cadastro
{
    public class MetaCadastro
    {
        private readonly IMetaRepositorio _metaRepositorio;
        private readonly MetaVendedorValidacao _validacao;

        public MetaCadastro(IMetaRepositorio metaRepositorio, MetaVendedorValidacao validacao)
        {
            _metaRepositorio = metaRepositorio;
            _validacao = validacao;
        }

        public async Task SalvarAsync(MetaVendedorDto meta, ProdutoDto produto)
        {
            var metasExistentes = await _metaRepositorio.ObterTodasAsync();

            _validacao.Validar(meta, new ObservableCollection<MetaVendedorDto>(metasExistentes), produto);

            bool ehEdicao = !string.IsNullOrEmpty(meta.Id);

            try
            {
                if (ehEdicao)
                    await _metaRepositorio.AtualizarAsync(meta);
                else
                    await _metaRepositorio.AdicionarAsync(meta);
            }
            catch (DbUpdateException ex) when (ex.InnerException?.Message.Contains("IX_Meta_VendedorId_ProdutoId_Periodicidade") == true)
            {
                throw new ValidationException("Já existe uma meta cadastrada para esse vendedor, produto e periodicidade.");
            }
        }

        public async Task ExcluirAsync(string id)
        {
            await _metaRepositorio.RemoverAsync(id);
        }
    }
}