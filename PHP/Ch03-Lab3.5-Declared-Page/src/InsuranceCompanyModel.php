<?php

declare(strict_types=1);

namespace ClinicHub\Settings;

use Attritect\Attributes\CrudPage;
use Attritect\Attributes\Field;
use Attritect\Attributes\Grid;
use Attritect\Attributes\Required;
use Attritect\Attributes\SafeText;
use Attritect\Attributes\Search;
use Attritect\Attributes\Unique;

// The book's example: ClinicHub's insurance companies screen.
#[CrudPage('insurance-companies', title: 'Insurance companies', itemTitle: 'Insurance company', defaultSort: 'name', permission: 'insurance')]
class InsuranceCompanyModel
{
    public int $id = 0;

    #[Grid(title: 'Name', sortable: true), Field(label: 'Name'), Required, SafeText(100), Unique, Search('contains')]
    public string $name = '';

    #[Grid(title: 'Approval needed'), Field(label: 'Requires pre-approval')]
    public bool $requiresApproval = false;
}
