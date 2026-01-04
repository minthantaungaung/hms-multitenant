using AutoMapper;
using Bim.Synapta.Ehr.Contracts.Specifications;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Bim.Synapta.Ehr.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public abstract class BaseApiController<TCreateDto, TUpdateDto, TDeleteDto, TKey, TGetByIdResponse, TCreateResponse, TUpdateResponse, TDeleteResponse, TGetAllResponse, TSearchResponse> : ControllerBase
    {
        protected readonly IMediator _mediator;
        protected readonly IMapper _mapper;
        protected readonly ILogger _logger;

        protected BaseApiController(IMediator mediator, IMapper mapper, ILogger logger)
        {
            _mediator = mediator;
            _mapper = mapper;
            _logger = logger;
        }

        public virtual IMediator Get_mediator()
        {
            return _mediator;
        }

        [HttpGet("{id}")]
        public virtual async Task<IActionResult> GetById(TKey id)
        {
            IRequest<TGetByIdResponse> query = GetByIdQuery(id);
            TGetByIdResponse result = await _mediator.Send(query);
            if (result == null) return NotFound();
            return Ok(result);
        }

        [HttpPost("create")]
        public virtual async Task<IActionResult> Create([FromBody] TCreateDto dto)
        {
            var domainEntity = _mapper.Map(GetCreateType(), dto);
            IRequest<TCreateResponse> command = CreateCommand(domainEntity);
            TCreateResponse id = await _mediator.Send(command);
            return Ok(id);
        }

        [HttpPut("update")]
        public virtual async Task<IActionResult> Update([FromBody] TUpdateDto dto)
        {
            var (id, data, updatedBy) = ExtractUpdateInfo(dto);
            var domainEntity = _mapper.Map(GetUpdateType(), data);
            IRequest<TUpdateResponse> command = UpdateCommand(id, domainEntity, updatedBy);
            TUpdateResponse updated = await _mediator.Send(command);
            return Ok(updated);
        }

        [HttpPost("delete")]
        public virtual async Task<IActionResult> Delete([FromBody] TDeleteDto dto)
        {
            var (id, updatedBy) = ExtractDeleteInfo(dto);
            IRequest<TDeleteResponse> command = DeleteCommand(id, updatedBy);
            TDeleteResponse deleted = await _mediator.Send(command);
            return Ok(deleted);
        }

        [HttpGet("all")]
        public virtual async Task<IActionResult> GetAll()
        {
            IRequest<TGetAllResponse> query = GetAllQuery();
            TGetAllResponse list = await _mediator.Send(query);
            return Ok(list);
        }

        [HttpGet("filtered-list")]
        public virtual async Task<IActionResult> GetFiltered(IQueryCollection query)
        {
            var qp = query.ParseQueryParameters();
            IRequest<TSearchResponse> searchQuery = SearchQuery(qp);
            TSearchResponse result = await _mediator.Send(searchQuery);
            return Ok(result);
        }

        #region Abstract methods to implement in concrete controllers
        protected abstract IRequest<TGetByIdResponse> GetByIdQuery(TKey id);
        protected abstract IRequest<TCreateResponse> CreateCommand(object entity);
        protected abstract IRequest<TUpdateResponse> UpdateCommand(TKey id, object entity, string updatedBy);
        protected abstract IRequest<TDeleteResponse> DeleteCommand(TKey id, string updatedBy);
        protected abstract IRequest<TGetAllResponse> GetAllQuery();
        protected abstract IRequest<TSearchResponse> SearchQuery(dynamic queryParams);
        protected abstract Type GetCreateType();
        protected abstract Type GetUpdateType();
        protected abstract (TKey id, object data, string updatedBy) ExtractUpdateInfo(TUpdateDto dto);
        protected abstract (TKey id, string updatedBy) ExtractDeleteInfo(TDeleteDto dto);
        #endregion
    }

}
