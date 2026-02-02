using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace mogaHMS.Services.Specifications
{
    public class ItemSpecification : BaseSpecification<Item>
    {
        public ItemSpecification(SearchRequest request)
            : base(i => true)

        {
            if (!string.IsNullOrWhiteSpace(request.SearchTerm))
            {
                AddCriteria(i => i.Name.Contains(request.SearchTerm));
            }

            if (!string.IsNullOrWhiteSpace(request.SortBy))
            {
                if (request.SortDescending)
                    ApplyOrderByDescending(e => EF.Property<object>(e, request.SortBy));
                else
                    ApplyOrderBy(e => EF.Property<object>(e, request.SortBy));
            }

            ApplyPagination((request.PageNumber - 1) * request.PageSize, request.PageSize);


            AddIncludes();
        }

        public ItemSpecification(int id)
            : base(i => i.Id == id && !i.IsDeleted)
        {
            AddIncludes();
        }

        private void AddIncludes()
        {
            AddInclude(i => i.Unit);
            AddInclude(i => i.Group);
            AddInclude(i => i.CreatedBy);
            AddInclude(i => i.UpdatedBy);
            AddInclude(i => i.Batches);
            AddInclude("Group.MainGroup");
        }


        public class ItemStoreBalanceSpecification : BaseSpecification<ItemBatch>
        {
            public ItemStoreBalanceSpecification(int itemId, int storeId)
                : base(x => x.ItemId == itemId && x.IsDeleted == false
                         && x.ReceiptPermission != null
                         && x.ReceiptPermission.StoreId == storeId)
            {
                AddInclude(x => x.ReceiptPermission);
            }
        }
        public class ItemsByIdsSpecification : BaseSpecification<Item>
        {
            public ItemsByIdsSpecification(IEnumerable<int> itemIds)
                : base(x => itemIds.Contains(x.Id))
            {
            }
        }
    }
}
